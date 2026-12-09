namespace AT.Extensions.XML.XUnit.Tests.XmlFeatures;

public sealed class XmlStructureSamplesTests
{
    [Fact]
    public void NamespacedCatalog_LoadsAndQueriesElementsByLocalName()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Catalog", "catalog-with-namespace.xml")).LoadFromFile();

        Assert.True(document.ValidateRootName("Catalog"));
        Assert.True(document.Root!.ValidateAttributeExists("generation"));
        Assert.Equal("2026-12", document.Root.GetAttributeValue("generation"));

        var products = XmlCollectionQueries.GetElementsByName(document, "Product").ToList();
        Assert.Equal(2, products.Count);
        Assert.Equal("PRD-001", products[0].GetAttributeValue("code"));
        Assert.Equal("Mechanical Keyboard", products[0].GetElementValue("Name"));
        Assert.Equal("29.50", products[1].GetElementValue("Price"));
    }

    [Fact]
    public void StructureShowcase_ContainsAttributesTextEmptyElementsCDataAndComments()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Xml Features", "structure-showcase.xml")).LoadFromFile();

        Assert.True(document.ValidateWellFormed());
        Assert.Equal("USR-001", document.Root!.GetAttributeValue("id"));
        Assert.Equal(string.Empty, document.Descendants("MiddleName").Single().Value);
        Assert.Contains(document.Descendants("Description").Single().Nodes(), node => node is XCData);
        Assert.Contains(document.DescendantNodes(), node => node is XComment);
        Assert.Equal(2, XmlCollectionQueries.GetElementsByName(document, "Tag").Count());
        Assert.Equal("testing", XmlCollectionQueries.GetElementsByName(document, "Tag").Last().Value);
    }

    [Fact]
    public void ValidateWellFormed_MalformedSample_ReturnsFalse()
    {
        var malformedXml = File.ReadAllText(SampleXmlFileProvider.GetPath("Invalid", "malformed-order.xml"));

        Assert.False(malformedXml.ValidateWellFormed());
    }
}