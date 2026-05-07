using System;
using System.Xml;
using System.Data.Common;

namespace DAL
{
    /// <summary>
    /// Descripción breve de LibXML.
    /// </summary>
    public class XMLHelper
    {

        public XMLHelper()
        {

        }

        public static string OpenTag(string Name)
        {
            return "<" + Name.Trim() + ">";
        }

        public static string CloseTag(string Name)
        {
            return "</" + Name.Trim() + ">";
        }

        public static string Tag(string Name, object Value)
        {
            string retStr = "";
            switch (Value.GetType().ToString())
            {
                case "System.String":
                    retStr = "<" + Name.Trim() + ">" + Value.ToString().Trim() + "</" + Name.Trim() + ">";
                    break;

                case "System.Boolean":
                    retStr = "<" + Name.Trim() + ">" + System.Convert.ToBoolean(Value).ToString() +
                              "</" + Name.Trim() + ">";
                    break;

                case "System.Int16":
                case "System.Int32":
                case "System.Int64":
                    retStr = "<" + Name.Trim() + ">" + System.Convert.ToInt64(Value).ToString() +
                             "</" + Name.Trim() + ">";
                    break;

                case "System.Double":
                    retStr = "<" + Name.Trim() + ">" + System.Convert.ToDouble(Value).ToString() +
                             "</" + Name.Trim() + ">";
                    break;

                case "System.DateTime":
                    retStr = "<" + Name.Trim() + ">" + System.DateTime.Parse(Value.ToString()).ToString("dd/mm/yyyy hh:mm:ss") + "</" + Name.Trim() + ">";
                    break;
            }
            return retStr;

        }

        public static string TagCDATA(string Name, string Value)
        {
            return "<" + Name.Trim() + ">" + "<![CDATA[" + Value.Trim() + "]]>" + "</" + Name.Trim() + ">";
        }

        public static string RsToXMLStr(DbDataReader reader, string RootNodeName, string NodeName, long PageNumber, long RowsPerPage)
        {
            XmlNode node;
            XmlNode nodeRoot;
            XmlDocument doc;

            doc = new XmlDocument();
            nodeRoot = AddRootNode(doc, RootNodeName);

            while (reader.Read() == true)
            {
                node = AddNode(doc, nodeRoot, NodeName, "");
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    AddNode(doc, node, reader.GetName(i), reader.GetValue(i).ToString());
                }
            }
            return doc.OuterXml;
        }

        public static XmlNode AddRootNode(XmlDocument doc, string Name)
        {
            XmlNode n;
            XmlElement el;
            n = doc.CreateNode(XmlNodeType.XmlDeclaration, "", "");
            //n = doc.CreateNode("<?xml version=\"1.0\"? encoding=\"utf-8\"?>", "", "");
            doc.AppendChild(n);
            el = doc.CreateElement("", Name, "");
            n = doc.AppendChild(el);
            el = null;
            return n;
        }

        public static XmlNode AddNode(XmlDocument doc, XmlNode Parent, string Name, string Value)
        {
            XmlNode n;
            XmlElement el;
            XmlText t;

            el = doc.CreateElement("", Name, "");
            t = doc.CreateTextNode(Value);
            el.AppendChild(t);
            n = Parent.AppendChild(el);
            el = null;
            t = null;
            return n;
        }

    }
}
