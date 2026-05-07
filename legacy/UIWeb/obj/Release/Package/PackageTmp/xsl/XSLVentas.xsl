<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:fo="http://www.w3.org/1999/XSL/Format"
xmlns:msxsl="urn:schemas-microsoft-com:xslt"
xmlns:js="urn:custom-javascript">
  <xsl:include href="Functions.xsl" />
  <xsl:template match="/">

    <table id="tblVentas" class="table">
      <tr>
        <th align="left">Id</th>
        <th align="right">F.Venta</th>
        <th align="center">Tipo Vta.</th>
        <th align="right">NºMesa</th>
        <th align="right">Camarero</th>
        <th align="right">Imp.Total</th>
      </tr>
      <xsl:choose>
        <xsl:when test="//Ventas/*">
          <xsl:apply-templates select="//Venta"/>
        </xsl:when>
        <xsl:otherwise>
          <tr>
            <td colspan="7" align="left" font-size="9">
              <br />
              <b>No hay items en la lista</b>
            </td>
          </tr>
        </xsl:otherwise>
      </xsl:choose>
    </table>

  </xsl:template>

  <xsl:template match="Venta">
    <tr>
      <td align="left" width="5%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="id_venta"/>&#xa0;
      </td>
      <td align="left" width="8%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="fecha_venta"/>&#xa0;
      </td>
      <td align="center" width="2%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="tipo_vta"/>&#xa0;
      </td>
      <td align="left" width="5%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="numero_mesa"/>&#xa0;
      </td>
      <td align="left" width="5%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="camarero"/>&#xa0;
      </td>
      <td align="right" width="1%" class="" nowrap="1"  font-size="9">
        <strong> $
          <xsl:value-of select="importe_total"/>&#xa0;
        </strong>
      </td>
    </tr>

  </xsl:template>
</xsl:stylesheet>
