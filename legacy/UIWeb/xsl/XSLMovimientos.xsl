<?xml version="1.0" encoding="iso-8859-1"?>
<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:fo="http://www.w3.org/1999/XSL/Format"
xmlns:msxsl="urn:schemas-microsoft-com:xslt"
xmlns:js="urn:custom-javascript">
  <xsl:include href="Functions.xsl" />
  <xsl:template match="/">

    <table id="tblVentas" class="table" >
      <tr>
        <th>#</th>
        <th align="left">Id</th>
        <th align="right">F.Venta</th>
        <th align="center">Tipo Vta.</th>
		    <th align="Left">Turno</th>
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
              <b>No hay items en la lista</b>
            </td>
          </tr>
        </xsl:otherwise>
      </xsl:choose>
    </table>

  </xsl:template>
  <xsl:decimal-format name="argentina" decimal-separator='.' grouping-separator=',' />
  <xsl:template match="Venta">
    <tr>
      <td width="1" valign="middle" class=""  font-size="9">
      </td>
      <td align="left" width="10%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="id_venta"/>&#xa0;
      </td>
      <td align="right" width="8%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="fecha_venta"/>&#xa0;
      </td>      
      <td align="center" width="4%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="tipo_vta"/>&#xa0;
      </td>
      <td align="left" width="10%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="turno"/>&#xa0;
      </td>
      <td align="right" width="10%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="numero_mesa"/>&#xa0;
      </td>
      <td align="right" width="10%" class="" nowrap="1"  font-size="9">
        <xsl:value-of select="camarero"/>&#xa0;
      </td>
      <td align="right" width="10%" class="" nowrap="1"  font-size="9">
         $ <xsl:value-of select="format-number(importe_total, '###,###.00', 'argentina')"/>&#xa0;
      </td>
    </tr>

  </xsl:template>
</xsl:stylesheet>
