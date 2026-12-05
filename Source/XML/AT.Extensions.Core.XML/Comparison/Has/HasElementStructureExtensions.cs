using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasElementStructureExtensions
    {
    public static bool HasElementStructure(this XDocument source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this XElement source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this XNode source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this XContainer source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this XmlDocument source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this XmlElement source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this XmlNode source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this string source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this StringBuilder source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this char[] source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this byte[] source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this Stream source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this MemoryStream source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this TextReader source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this FileInfo source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this Uri source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this HttpResponseMessage source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this HttpContent source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this DirectoryInfo source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this JsonDocument source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    public static bool HasElementStructure(this object source, string? elementName = null)
        {
        return HasElementStructurePrivate(source, elementName);
    }

    private static bool HasElementStructurePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var elements = XmlExtensionRuntime.AllElements(source); if (!string.IsNullOrWhiteSpace(elementName)) elements = elements.Where(__LocalFunction0); return elements.Any(__LocalFunction1);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.HasElements || e.HasAttributes;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasElementStructure was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasElementStructure is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasElementStructure.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasElementStructure.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasElementStructure.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasElementStructure completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasElementStructure.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasElementStructure could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasElementStructure could not complete the requested XML operation.", exception);
        }
    }
}