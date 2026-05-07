<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:fo="http://www.w3.org/1999/XSL/Format"
xmlns:msxsl="urn:schemas-microsoft-com:xslt"
xmlns:js="urn:custom-javascript">
  <xsl:include href="Functions.xsl" />
  <xsl:template match="/">
    <table id="tblComandas" class="table">
      <thead class="thead-dark">
        <tr>
          <th scope="col">Comanda</th>
          <th scope="col">Venta</th>
          <th scope="col">FecApertura</th>
          <th scope="col" class="ocultar">Usr.Apertura</th>
          <th scope="col" class="ocultar">Salon</th>
          <th scope="col">MesaNº</th>
          <th scope="col" class="ocultar">FecCierre</th>
          <th scope="col" class="ocultar">Usr.Cierre</th>
          <th scope="col" style="text-align:right">Imp.Total</th>
        </tr>
      </thead>
      <xsl:choose>
        <xsl:when test="//Comandas/*">
          <xsl:apply-templates select="//Comanda"/>
        </xsl:when>
        <xsl:otherwise>
          <tr>
            <td colspan="7" align="left" font-size="9">
              <br />
              <b>No hay items en la lista.</b>
            </td>
          </tr>
        </xsl:otherwise>
      </xsl:choose>
    </table>

  </xsl:template>
  <xsl:decimal-format name="argentina" decimal-separator='.' grouping-separator=',' />

  <xsl:template match="Comanda">
    <tr class="alt" onmouseover="this.style.backgroundColor='#FFCC80'" onmouseout="this.style.backgroundColor='#FFFFFF'">
      <td class="" nowrap="1"  font-size="9">
        <xsl:value-of select="comanda"/>&#xa0;
      </td>
      <td class="" nowrap="1"  font-size="9">
        <xsl:value-of select="id_venta"/>&#xa0;
      </td>
      <td class="" nowrap="1"  font-size="9">
        <xsl:value-of select="fecha_apertura"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9">
        <xsl:value-of select="usuario_apertura"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9">
        <xsl:value-of select="salon"/>&#xa0;
      </td>
      <td class="" nowrap="1"  font-size="9" style="text-align:left">
        <xsl:value-of select="numero_mesa"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9">
        <xsl:value-of select="fecha_cierre"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9">
        <xsl:value-of select="usuario_cierre"/>&#xa0;
      </td>
      <td class="" nowrap="1"  font-size="9" style="text-align:right">
        <strong>
           <xsl:value-of select="format-number(importe_total, '##0.00', 'argentina')"/>&#xa0;
        </strong>
      </td>
    </tr>
  </xsl:template>
</xsl:stylesheet>