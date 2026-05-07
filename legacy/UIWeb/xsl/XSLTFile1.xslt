<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
  xmlns:msxsl="urn:schemas-microsoft-com:xslt"
  xmlns:user="urn:my-scripts">
  <msxsl:script language="C#" implements-prefix="user">
    <![CDATA[  
  public string discount(string price){  
    char[] trimChars = { '$' };  
    //trim leading $, convert price to type double  
    double discount_value = Convert.ToDouble(price.TrimStart(trimChars));  
    //apply 10% discount and round appropriately  
    discount_value = .9*discount_value;  
    //convert value to decimal and format as currency  
    string discount_price = discount_value.ToString("C");  
    return discount_price;  
  }  
  ]]>
  </msxsl:script>
  <xsl:template match="Ventas">
    <table border="1">
      <tr>
        <th align="left">Id</th>
        <th align="right">F.Venta</th>
        <th align="center">Tipo Vta.</th>
        <th align="right">NºMesa</th>
        <th align="right">Camarero</th>
        <th align="right">Imp.Total</th>


      </tr>
      <xsl:for-each select="Venta">
        <tr>
          <td>
            <xsl:value-of select="id_venta"/>
          </td>
          <td>
            <xsl:value-of select="fecha_venta"/>
          </td>
          <td>
            <xsl:value-of select="tipo_vta"/>
          </td>
          <td>
            <xsl:value-of select="numero_mesa"/>
          </td>
          <td>
            <xsl:value-of select="camarero"/>
          </td>
          <td>
            <xsl:value-of select="importe_total"/>
          </td>
          <!--<xsl:choose>
            <xsl:when test="genre = 'Fantasy'">
              <td>
                <xsl:value-of select="user:discount(price)"/>
              </td>
            </xsl:when>
            <xsl:otherwise>
              <td>
                <xsl:value-of select="price"/>
              </td>
            </xsl:otherwise>
          </xsl:choose>-->
        </tr>
      </xsl:for-each>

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
</xsl:stylesheet>
