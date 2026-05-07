using System;
using System.IO;
using System.Security;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;

namespace AFIP
{
    public class LogIn
    {
        private static UInt32 UniqueId; // Entero de 32 bits sin signo que identifica el requerimiento
        private static DateTime GenerationTime; // Momento en que fue generado el requerimiento
        private static DateTime ExpirationTime; // Momento en el que expira la solicitud
        private static string Service; // Identificacion del WSN para el cual se solicita el TA
        private static string Sign; // Firma de seguridad recibida en la respuesta
        private static string Token; // Token de seguridad recibido en la respuesta
        private static XmlDocument XmlLoginTicketRequest = null;
        private static XmlDocument XmlLoginTicketResponse = null;
        private static string RutaDelCertificadoFirmante;
        private static string XmlStrLoginTicketRequestTemplate = "<loginTicketRequest><header><uniqueId></uniqueId><generationTime></generationTime><expirationTime></expirationTime></header><service></service></loginTicketRequest>";
        private static bool _verboseMode = true;
        private static UInt32 _globalUniqueID = 0; // OJO! NO ES THREAD-SAFE

        private static string CUIT = System.Configuration.ConfigurationManager.AppSettings["CUIT"].ToString();

        public static FE.FEAuthRequest ObtenerLoginTicketResponse()
        {
            const string ID_FNC = "[ObtenerLoginTicketResponse]";

            SecureString strPasswordSecureString = new SecureString();
            string pass = System.Configuration.ConfigurationManager.AppSettings["PASS"].ToString();

            for (int i = 0; i < pass.Length; i++)
                strPasswordSecureString.AppendChar(Convert.ToChar(pass.Substring(i, 1)));

            strPasswordSecureString.MakeReadOnly();

            string ruta = "simplesoft.pfx";

            RutaDelCertificadoFirmante = ruta;
            _verboseMode = true;
            CertificadosX509Lib.VerboseMode = true;
            string cmsFirmadoBase64 = null;
            string loginTicketResponse = null;
            XmlNode xmlNodoUniqueId = default(XmlNode);
            XmlNode xmlNodoGenerationTime = default(XmlNode);
            XmlNode xmlNodoExpirationTime = default(XmlNode);
            XmlNode xmlNodoService = default(XmlNode);

            // PASO 1: Genero el Login Ticket Request
            try
            {
                _globalUniqueID += 1;

                XmlLoginTicketRequest = new XmlDocument();
                XmlLoginTicketRequest.LoadXml(XmlStrLoginTicketRequestTemplate);

                xmlNodoUniqueId = XmlLoginTicketRequest.SelectSingleNode("//uniqueId");
                xmlNodoGenerationTime = XmlLoginTicketRequest.SelectSingleNode("//generationTime");
                xmlNodoExpirationTime = XmlLoginTicketRequest.SelectSingleNode("//expirationTime");
                xmlNodoService = XmlLoginTicketRequest.SelectSingleNode("//service");
                xmlNodoGenerationTime.InnerText = DateTime.Now.AddMinutes(-10).ToString("s");
                xmlNodoExpirationTime.InnerText = DateTime.Now.AddMinutes(+10).ToString("s");
                xmlNodoUniqueId.InnerText = Convert.ToString(_globalUniqueID);
                xmlNodoService.InnerText = "wsfe";
                Service = "wsfe";
            }
            catch (Exception excepcionAlGenerarLoginTicketRequest)
            {
                throw new Exception(ID_FNC + "***Error GENERANDO el LoginTicketRequest : " + excepcionAlGenerarLoginTicketRequest.Message + excepcionAlGenerarLoginTicketRequest.StackTrace);
            }

            // PASO 2: Firmo el Login Ticket Request
            try
            {
                X509Certificate2 certFirmante = CertificadosX509Lib.ObtieneCertificadoDesdeArchivo(
                    RutaDelCertificadoFirmante, strPasswordSecureString);

                // Convierto el Login Ticket Request a bytes, firmo el msg y lo convierto a Base64
                Encoding EncodedMsg = Encoding.UTF8;
                byte[] msgBytes = EncodedMsg.GetBytes(XmlLoginTicketRequest.OuterXml);
                byte[] encodedSignedCms = CertificadosX509Lib.FirmaBytesMensaje(msgBytes, certFirmante);
                cmsFirmadoBase64 = Convert.ToBase64String(encodedSignedCms);

            }
            catch (Exception excepcionAlFirmar)
            {
                throw new Exception(ID_FNC + "***Error FIRMANDO el LoginTicketRequest : " + excepcionAlFirmar.Message);
            }

            // PASO 3: Invoco al WSAA para obtener el Login Ticket Response
            try
            {
                WSAA.LoginCMSService servicioWsaa = new WSAA.LoginCMSService();
                servicioWsaa.Url = "https://wsaahomo.afip.gov.ar/ws/services/LoginCms";

                // Veo si hay que salir a traves de un proxy
                //if (dirProxy != null)
                //{
                //    servicioWsaa.Proxy = new WebProxy(dirProxy, true);
                //    //if (proxyUser != null)
                //    //{
                //    //    NetworkCredential Credentials = new NetworkCredential(proxyUser, proxyPassword);
                //    //    servicioWsaa.Proxy.Credentials = Credentials;
                //    //}
                //}

                
                string curFile = @"simplesoft.pfx";
                if (File.Exists(curFile))
                {
                    XmlDocument xDoc = new XmlDocument();
                    xDoc.Load("simplesoft.pfx");
                    ExpirationTime = DateTime.Parse(xDoc.SelectSingleNode("//expirationTime").InnerText);
                    if (DateTime.Now < ExpirationTime)
                    {
                        XmlLoginTicketResponse = xDoc;

                    }
                    else
                    {
                        File.Delete(curFile);
                        loginTicketResponse = servicioWsaa.loginCms(cmsFirmadoBase64);
                        XmlLoginTicketResponse = new XmlDocument();
                        XmlLoginTicketResponse.LoadXml(loginTicketResponse);
                        XmlLoginTicketResponse.Save(curFile);
                    }
                }
                else
                {
                    loginTicketResponse = servicioWsaa.loginCms(cmsFirmadoBase64);
                    XmlLoginTicketResponse = new XmlDocument();
                    XmlLoginTicketResponse.LoadXml(loginTicketResponse);
                    XmlLoginTicketResponse.Save(curFile);
                }

            }
            catch (Exception excepcionAlInvocarWsaa)
            {
                throw new Exception(ID_FNC + "***Error INVOCANDO al servicio WSAA : " + excepcionAlInvocarWsaa.Message);
            }

            // PASO 4: Analizo el Login Ticket Response recibido del WSAA
            try
            {



                UniqueId = UInt32.Parse(XmlLoginTicketResponse.SelectSingleNode("//uniqueId").InnerText);
                GenerationTime = DateTime.Parse(XmlLoginTicketResponse.SelectSingleNode("//generationTime").InnerText);
                ExpirationTime = DateTime.Parse(XmlLoginTicketResponse.SelectSingleNode("//expirationTime").InnerText);

                FE.FEAuthRequest obj = new FE.FEAuthRequest();

                obj.Sign = XmlLoginTicketResponse.SelectSingleNode("//sign").InnerText;
                obj.Token = XmlLoginTicketResponse.SelectSingleNode("//token").InnerText;
                obj.Cuit = long.Parse(CUIT);
                return obj;

            }
            catch (Exception excepcionAlAnalizarLoginTicketResponse)
            {
                return null;
                throw new Exception(ID_FNC + "***Error ANALIZANDO el LoginTicketResponse : " + excepcionAlAnalizarLoginTicketResponse.Message);
            }

        }
    }
    class CertificadosX509Lib
    {
        public static bool VerboseMode = false;

        /// <summary>
        /// Firma mensaje
        /// </summary>
        /// <param name="argBytesMsg">Bytes del mensaje</param>
        /// <param name="argCertFirmante">Certificado usado para firmar</param>
        /// <returns>Bytes del mensaje firmado</returns>
        /// <remarks></remarks>
        public static byte[] FirmaBytesMensaje(byte[] argBytesMsg, X509Certificate2 argCertFirmante)
        {
            const string ID_FNC = "[FirmaBytesMensaje]";
            try
            {
                // Pongo el mensaje en un objeto ContentInfo (requerido para construir el obj SignedCms)
                ContentInfo infoContenido = new ContentInfo(argBytesMsg);
                SignedCms cmsFirmado = new SignedCms(infoContenido);

                // Creo objeto CmsSigner que tiene las caracteristicas del firmante
                CmsSigner cmsFirmante = new CmsSigner(argCertFirmante);
                cmsFirmante.IncludeOption = X509IncludeOption.EndCertOnly;

                // Firmo el mensaje PKCS #7
                cmsFirmado.ComputeSignature(cmsFirmante);

                // Encodeo el mensaje PKCS #7.
                return cmsFirmado.Encode();
            }
            catch (Exception excepcionAlFirmar)
            {
                throw new Exception(ID_FNC + "***Error al firmar: " + excepcionAlFirmar.Message);
            }
        }

        /// <summary>
        /// Lee certificado de disco
        /// </summary>
        /// <param name="argArchivo">Ruta del certificado a leer.</param>
        /// <returns>Un objeto certificado X509</returns>
        /// <remarks></remarks>
        public static X509Certificate2 ObtieneCertificadoDesdeArchivo(string argArchivo, SecureString argPassword)
        {
            const string ID_FNC = "[ObtieneCertificadoDesdeArchivo]";
            X509Certificate2 objCert = new X509Certificate2();
            try
            {
                if (argPassword.IsReadOnly())
                {
                    objCert.Import(File.ReadAllBytes(argArchivo), argPassword, X509KeyStorageFlags.PersistKeySet);
                }
                else
                {
                    objCert.Import(File.ReadAllBytes(argArchivo));
                }
                return objCert;
            }
            catch (Exception excepcionAlImportarCertificado)
            {
                throw new Exception(ID_FNC + "***Error al leer certificado: " + excepcionAlImportarCertificado.Message);
            }
        }
    }
}
