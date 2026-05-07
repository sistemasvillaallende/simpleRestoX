<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet version="2.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:fo="http://www.w3.org/1999/XSL/Format"
xmlns:msxsl="urn:schemas-microsoft-com:xslt"
xmlns:js="urn:custom-javascript">
  <xsl:include href="Functions.xsl" />
  <xsl:template match="/">
    <table id="tblInforme" class="table">
      <thead class="thead-dark">
        <tr>
          <!--<th scope="col" class="ocultar">Turno</th>-->
          <th scope="col">Fecha Vta</th>
          <th scope="col">Id Venta</th>
          <th scope="col" class="ocultar">Camarero</th>
          <th scope="col">Categoria</th>
          <th scope="col" class="ocultar">Id</th>
          <th scope="col">Producto</th>
          <th scope="col" class="ocultar" style="text-align:right">Imp.</th>
          <th scope="col" class="ocultar" style="text-align:right">Cant.</th>
          <th scope="col" style="text-align:right">Imp.Total</th>
        </tr>
      </thead>
      <xsl:choose>
        <xsl:when test="//Productos/*">
          <xsl:apply-templates select="//Producto"/>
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
  <xsl:decimal-format name="argentina" decimal-separator='.' grouping-separator=',' />
  <xsl:template match="Producto">
    <tr class="alt" onmouseover="this.style.backgroundColor='#FFCC80'" onmouseout="this.style.backgroundColor='#FFFFFF'">
      <td class="" nowrap="1"  font-size="9">
        <xsl:value-of select="fecha_venta"/>&#xa0;
      </td>
      <td class="" nowrap="1"  font-size="9">
        <xsl:value-of select="id_venta"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9">
        <xsl:value-of select="camarero"/>&#xa0;
      </td>
      <td nowrap="1"  font-size="9">
        <xsl:value-of select="categoria"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9">
        <xsl:value-of select="id_producto"/>&#xa0;
      </td>
      <td nowrap="1"  font-size="9">
        <strong>
          <xsl:value-of select="producto"/>&#xa0;
        </strong>
      </td>
      <td class="ocultar" nowrap="1"  font-size="9" style="text-align:right">
        <xsl:value-of select="format-number(importe, '##0.00', 'argentina')"/>&#xa0;
      </td>
      <td class="ocultar" nowrap="1"  font-size="9" style="text-align:right">
        <xsl:value-of select="cantidad"/>&#xa0;
      </td>
      <td class="" nowrap="1"  font-size="9" style="text-align:right">
        <strong>
          <xsl:value-of select="format-number(total, '##0.00', 'argentina')"/>&#xa0;
        </strong>
      </td>
    </tr>
  </xsl:template>
</xsl:stylesheet>
