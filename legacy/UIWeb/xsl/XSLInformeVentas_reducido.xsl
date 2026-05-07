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
          <th scope="col">Fecha</th>
          <th scope="col">Id Venta</th>
          <th scope="col" class="ocultar">Turno</th>
          <!--<th scope="col" class="">Cajero</th>-->
          <th scope="col">Camarero</th>
          <th scope="col" class="">Mesa Nº</th>
          <th scope="col" class="">NºFactura</th>
          <th scope="col" class="ocultar">Con Dto.</th>
          <th scope="col" style="text-align:right">Imp.Total</th>
          <th scope="col" class="ocultar" style="text-align:left">MediodePago</th>          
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
    <tbody>
      <tr class="" onmouseover="this.style.backgroundColor='#FFCC80'" 
        onmouseout="this.style.backgroundColor='#FFFFFF'">
        <td scope="col" nowrap="1"  font-size="9">
          <xsl:value-of select="fecha"/>&#xa0;
        </td>
        <td scope="col" nowrap="1"  font-size="9">
          <xsl:value-of select="id_venta"/>&#xa0;
        </td>
        <td scope="col" nowrap="1" class="ocultar" font-size="9">
          <xsl:value-of select="turno"/>&#xa0;
        </td>
        <!--<td class="" nowrap="1"  font-size="9">
          <xsl:value-of select="cajero"/>&#xa0;
        </td>-->
        <td scope="col" nowrap="1"  font-size="9">
          <xsl:value-of select="camarero"/>&#xa0;
        </td>
        <td scope="col" nowrap="1"  font-size="9">
          <xsl:value-of select="numero_mesa"/>&#xa0;
        </td>
        
        <td scope="col" nowrap="1"  font-size="9">
          <xsl:value-of select="nro_factura"/>&#xa0;
        </td>
        <td class="ocultar" nowrap="1"  font-size="9">
          <xsl:value-of select="tiene_descuento"/>&#xa0;
        </td>
        <td scope="col" nowrap="1"  font-size="9" style="text-align:right">
          <strong>
            <xsl:value-of select="format-number(importe_total, '##0.00', 'argentina')"/>&#xa0;
          </strong>
        </td>
        <td class="ocultar" scope="col" TextMode="MultiLine"  font-size="9">
          <xsl:value-of select="mediodepago"/>&#xa0;
        </td>
      </tr>
    </tbody>
  </xsl:template>
</xsl:stylesheet>
