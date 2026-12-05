using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetDistinctElementsExtensions
    {
    public static HashSet<XElement> GetDistinctElements(this XDocument source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this XElement source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this XNode source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this XContainer source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this XmlDocument source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this XmlElement source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this XmlNode source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this string source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this StringBuilder source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this char[] source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this byte[] source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this Stream source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this MemoryStream source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this TextReader source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this FileInfo source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this Uri source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this HttpResponseMessage source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this HttpContent source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this DirectoryInfo source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this JsonDocument source)
        {
        return GetDistinctElementsPrivate(source);
    }

    public static HashSet<XElement> GetDistinctElements(this object source)
        {
        return GetDistinctElementsPrivate(source);
    }

    private static HashSet<XElement> GetDistinctElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetDistinctElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetDistinctElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetDistinctElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetDistinctElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetDistinctElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetDistinctElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetDistinctElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetDistinctElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetDistinctElements could not complete the requested XML operation.", exception);
        }
    }
}