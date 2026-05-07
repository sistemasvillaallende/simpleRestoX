<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:fo="http://www.w3.org/1999/XSL/Format"
xmlns:msxsl="urn:schemas-microsoft-com:xslt"
xmlns:js="urn:custom-javascript">
  <xsl:include href="Functions.xsl" />
  <xsl:template match="/">
    <table id="tblVentas" class="table">
      <thead class="thead-dark">
        <tr>
          <th scope="col">FechaVta</th>
          <th scope="col" class="ocultar">Camarero</th>
          <th scope="col">Cliente</th>
          <th scope="col" class="ocultar">Cuit</th>
          <th scope="col" class="ocultar">Comanda</th>
          <th scope="col" class="ocultar">MesaNº</th>
          <th scope="col" class="ocultar">NºFactura</th>
          <th scope="col" style="text-align:right">Imp.Total</th>
          <th scope="col" class="ocultar">FecAnula</th>
          <th scope="col" class="ocultar" style="text-align:right">NºCompA.</th>
        </tr>
      </thead>
      <xsl:choose>
        <xsl:when test="//Ventas/*">
          <xsl:apply-templates select="//Venta"/>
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

  <xsl:template match="Venta">
      <tr class="alt" onmouseover="this.style.backgroundColor='#FFCC80'" onmouseout="this.style.backgroundColor='#FFFFFF'">
        <td class="" nowrap="1"  font-size="9">
          <xsl:value-of select="fecha_venta"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9">
          <xsl:value-of select="camarero"/>&#xa0;
        </td>
        <td class="" nowrap="1"  font-size="9">
          <xsl:value-of select="cliente"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9">
          <xsl:value-of select="cuit_cliente"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9" style="text-align:right">
          <xsl:value-of select="comanda"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9" style="text-align:right">
          <xsl:value-of select="mesa"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9">
          <xsl:value-of select="nro_factura"/>&#xa0;
        </td>
        <td class="" nowrap="1"  font-size="9" style="text-align:right">
          <strong>
             <xsl:value-of select="format-number(importe_total, '###.00', 'argentina')"/>&#xa0;
             <xsl:value-of select="format-number(importe_total, '###,00', 'argentina')"/>&#xa0;
             <xsl:value-of select="format-number(importe_total, '##0.00', 'argentina')"/>&#xa0;
          </strong>
        </td>
        <td class="ocultar" nowrap="1"  font-size="9">
          <xsl:value-of select="fecha_anula"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9">
          <xsl:value-of select="nro_comp_anula"/>&#xa0;
        </td>
      </tr>
  </xsl:template>
</xsl:stylesheet>