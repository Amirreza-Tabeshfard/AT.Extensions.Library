using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetUniqueElementsExtensions
    {
    public static HashSet<XElement> GetUniqueElements(this XDocument source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this XElement source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this XNode source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this XContainer source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this XmlDocument source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this XmlElement source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this XmlNode source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this string source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this StringBuilder source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this char[] source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this byte[] source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this Stream source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this MemoryStream source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this TextReader source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this FileInfo source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this Uri source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this HttpResponseMessage source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this HttpContent source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this DirectoryInfo source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this JsonDocument source)
        {
        return GetUniqueElementsPrivate(source);
    }

    public static HashSet<XElement> GetUniqueElements(this object source)
        {
        return GetUniqueElementsPrivate(source);
    }

    private static HashSet<XElement> GetUniqueElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return new HashSet<XElement>(XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0).Select(__LocalFunction1));

            String __LocalFunction0(XElement e)
                {
            return e.ToString(SaveOptions.DisableFormatting);
            }
            XElement __LocalFunction1(IGrouping<String, XElement> g)
                {
            return new XElement(g.First());
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetUniqueElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetUniqueElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetUniqueElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetUniqueElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetUniqueElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetUniqueElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetUniqueElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetUniqueElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetUniqueElements could not complete the requested XML operation.", exception);
        }
    }
}