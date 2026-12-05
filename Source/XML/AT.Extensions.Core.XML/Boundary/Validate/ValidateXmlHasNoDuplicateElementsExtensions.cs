using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlHasNoDuplicateElementsExtensions
    {
    public static bool ValidateXmlHasNoDuplicateElements(this object source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XDocument source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XElement source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XNode source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XContainer source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XmlDocument source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XmlElement source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this XmlNode source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this string source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this StringBuilder source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this char[] source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this byte[] source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this Stream source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this MemoryStream source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this TextReader source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this FileInfo source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this DirectoryInfo source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this Uri source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this HttpResponseMessage source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this HttpContent source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this JsonDocument source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateElements(this IEnumerable<XElement> source)
        {
        return ValidateXmlHasNoDuplicateElementsPrivate(source);
    }

    private static bool ValidateXmlHasNoDuplicateElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).All(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
                XName __LocalFunction1(XElement child)
                    {
                return child.Name;
                }
                Boolean __LocalFunction2(IGrouping<XName, XElement> g)
                    {
                return g.Count() == 1;
                }
            return e.Elements().GroupBy(__LocalFunction1).All(__LocalFunction2);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlHasNoDuplicateElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlHasNoDuplicateElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlHasNoDuplicateElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlHasNoDuplicateElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlHasNoDuplicateElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlHasNoDuplicateElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlHasNoDuplicateElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlHasNoDuplicateElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlHasNoDuplicateElements could not complete the requested XML operation.", exception);
        }
    }
}