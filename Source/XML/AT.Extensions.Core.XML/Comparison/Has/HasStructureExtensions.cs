using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasStructureExtensions
    {
    public static bool HasStructure(this XDocument source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this XElement source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this XNode source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this XContainer source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this XmlDocument source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this XmlElement source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this XmlNode source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this string source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this StringBuilder source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this char[] source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this byte[] source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this Stream source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this MemoryStream source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this TextReader source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this FileInfo source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this Uri source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this HttpResponseMessage source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this HttpContent source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this DirectoryInfo source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this JsonDocument source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    public static bool HasStructure(this object source, string? elementName = null)
        {
        return HasStructurePrivate(source, elementName);
    }

    private static bool HasStructurePrivate(object? __xmlSource, string? elementName)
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
            return e.HasElements || e.HasAttributes || e.Nodes().Any();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasStructure was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasStructure is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasStructure.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasStructure.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasStructure.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasStructure completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasStructure.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasStructure could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasStructure could not complete the requested XML operation.", exception);
        }
    }
}