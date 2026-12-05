using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlHasNoDuplicateAttributesExtensions
    {
    public static bool VerifyXmlHasNoDuplicateAttributes(this XDocument source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this XElement source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this XNode source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this XContainer source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this XmlDocument source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this XmlElement source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this XmlNode source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this string source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this StringBuilder source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this char[] source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this byte[] source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this Stream source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this MemoryStream source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this TextReader source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this FileInfo source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this Uri source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this HttpResponseMessage source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this HttpContent source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this DirectoryInfo source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this JsonDocument source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool VerifyXmlHasNoDuplicateAttributes(this object source)
        {
        return VerifyXmlHasNoDuplicateAttributesPrivate(source);
    }

    private static bool VerifyXmlHasNoDuplicateAttributesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Value;
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).All(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
                XName __LocalFunction1(XAttribute a)
                    {
                return a.Name;
                }
                Boolean __LocalFunction2(IGrouping<XName, XAttribute> g)
                    {
                return g.Count() == 1;
                }
            return e.Attributes().GroupBy(__LocalFunction1).All(__LocalFunction2);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlHasNoDuplicateAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlHasNoDuplicateAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlHasNoDuplicateAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlHasNoDuplicateAttributes.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlHasNoDuplicateAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlHasNoDuplicateAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlHasNoDuplicateAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlHasNoDuplicateAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlHasNoDuplicateAttributes could not complete the requested XML operation.", exception);
        }
    }
}