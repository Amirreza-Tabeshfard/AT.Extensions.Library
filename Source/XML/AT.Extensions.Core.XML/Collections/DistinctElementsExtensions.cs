using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class DistinctElementsExtensions
    {
    public static HashSet<XElement> DistinctElements(this XDocument source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this XElement source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this XNode source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this XContainer source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this XmlDocument source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this XmlElement source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this XmlNode source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this string source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this StringBuilder source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this char[] source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this byte[] source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this Stream source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this MemoryStream source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this TextReader source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this FileInfo source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this Uri source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this HttpResponseMessage source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this HttpContent source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this DirectoryInfo source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this JsonDocument source)
        {
        return DistinctElementsPrivate(source);
    }

    public static HashSet<XElement> DistinctElements(this object source)
        {
        return DistinctElementsPrivate(source);
    }

    private static HashSet<XElement> DistinctElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DistinctElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DistinctElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DistinctElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DistinctElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DistinctElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DistinctElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DistinctElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DistinctElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DistinctElements could not complete the requested XML operation.", exception);
        }
    }
}