using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSiblingStructuresExtensions
    {
    public static bool HasSiblingStructures(this XDocument source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this XElement source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this XNode source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this XContainer source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this XmlDocument source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this XmlElement source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this XmlNode source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this string source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this StringBuilder source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this char[] source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this byte[] source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this Stream source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this MemoryStream source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this TextReader source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this FileInfo source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this Uri source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this HttpResponseMessage source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this HttpContent source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this DirectoryInfo source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this JsonDocument source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    public static bool HasSiblingStructures(this object source, string? elementName = null)
        {
        return HasSiblingStructuresPrivate(source, elementName);
    }

    private static bool HasSiblingStructuresPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (source is not XElement element || element.Parent is null) return false; var siblings = element.Parent.Elements().Where(__LocalFunction0); if (!string.IsNullOrWhiteSpace(elementName)) siblings = siblings.Where(__LocalFunction1); var signature = string.Join("|", element.Elements().Select(__LocalFunction2)); return siblings.Any(__LocalFunction3);

            Boolean __LocalFunction0(XElement e)
                {
            return !ReferenceEquals(e, element);
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            String __LocalFunction2(XElement e)
                {
            return e.Name.ToString();
            }
            Boolean __LocalFunction3(XElement s)
                {
                String __LocalFunction4(XElement e)
                    {
                return e.Name.ToString();
                }
            return string.Equals(signature, string.Join("|", s.Elements().Select(__LocalFunction4)), StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSiblingStructures was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSiblingStructures is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSiblingStructures.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSiblingStructures.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSiblingStructures.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSiblingStructures completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSiblingStructures.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSiblingStructures could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSiblingStructures could not complete the requested XML operation.", exception);
        }
    }
}