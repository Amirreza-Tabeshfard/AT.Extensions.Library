using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlHasNoDuplicateAttributesExtensions
    {
    public static bool ValidateXmlHasNoDuplicateAttributes(this object source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XDocument source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XElement source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XNode source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XContainer source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XmlDocument source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XmlElement source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this XmlNode source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this string source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this StringBuilder source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this char[] source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this byte[] source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this Stream source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this MemoryStream source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this TextReader source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this FileInfo source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this DirectoryInfo source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this Uri source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this HttpResponseMessage source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this HttpContent source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this JsonDocument source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    public static bool ValidateXmlHasNoDuplicateAttributes(this IEnumerable<XElement> source)
        {
        return ValidateXmlHasNoDuplicateAttributesPrivate(source);
    }

    private static bool ValidateXmlHasNoDuplicateAttributesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ValidateXmlHasNoDuplicateAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlHasNoDuplicateAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlHasNoDuplicateAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlHasNoDuplicateAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlHasNoDuplicateAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlHasNoDuplicateAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlHasNoDuplicateAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlHasNoDuplicateAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlHasNoDuplicateAttributes could not complete the requested XML operation.", exception);
        }
    }
}