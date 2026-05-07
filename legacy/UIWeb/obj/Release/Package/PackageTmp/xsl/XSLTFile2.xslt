<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet"
                version="1.0">
  <xsl:output encoding="utf-8" />
  <xsl:template match="NewDataSet">
    <xsl:text disable-output-escaping="yes">
    <![CDATA[<?mso-application progid="Excel.Sheet"?> ]]>    
    </xsl:text>
    <ss:Workbook>
      <ss:Worksheet ss:Name="Sheet1">
        <ss:Table>
          <xsl:apply-templates select="Table1"/>
        </ss:Table>
      </ss:Worksheet>
    </ss:Workbook>
  </xsl:template>
  <xsl:template match="Table1">
    <ss:Row>
      <ss:Cell>
        <ss:Data ss:Type="String">
          <xsl:value-of select="camarero"/>
        </ss:Data>
      </ss:Cell>
      <ss:Cell>
        <ss:Data ss:Type="Number">
          <xsl:value-of select="importe_total"/>
        </ss:Data>
      </ss:Cell>
    </ss:Row>
  </xsl:template>
</xsl:stylesheet>