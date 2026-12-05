using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SummarizeElementsExtensions
    {
    public static decimal SummarizeElements(this XDocument source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this XElement source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this XNode source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this XContainer source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this XmlDocument source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this XmlElement source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this XmlNode source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this string source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this StringBuilder source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this char[] source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this byte[] source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this Stream source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this MemoryStream source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this TextReader source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this FileInfo source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this Uri source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this HttpResponseMessage source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this HttpContent source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this DirectoryInfo source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this JsonDocument source)
        {
        return SummarizeElementsPrivate(source);
    }

    public static decimal SummarizeElements(this object source)
        {
        return SummarizeElementsPrivate(source);
    }

    private static decimal SummarizeElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Sum();

            Decimal __LocalFunction0(XElement e)
                {
            return decimal.TryParse(e.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : 0m;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for SummarizeElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SummarizeElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SummarizeElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SummarizeElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SummarizeElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SummarizeElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SummarizeElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SummarizeElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SummarizeElements could not complete the requested XML operation.", exception);
        }
    }
}