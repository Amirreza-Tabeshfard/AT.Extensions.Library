using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAllElementDoublesExtensions
    {
    public static IEnumerable<double> GetAllElementDoubles(this XDocument source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this XElement source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this XNode source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this XContainer source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this XmlDocument source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this XmlElement source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this XmlNode source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this string source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this StringBuilder source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this char[] source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this byte[] source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this Stream source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this MemoryStream source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this TextReader source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this FileInfo source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this Uri source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this HttpResponseMessage source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this HttpContent source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this DirectoryInfo source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this JsonDocument source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    public static IEnumerable<double> GetAllElementDoubles(this object source)
        {
        return GetAllElementDoublesPrivate(source);
    }

    private static IEnumerable<double> GetAllElementDoublesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2);

            Double? __LocalFunction0(XElement e)
                {
            return double.TryParse(e.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
            }
            Boolean __LocalFunction1(Double? v)
                {
            return v.HasValue;
            }
            Double __LocalFunction2(Double? v)
                {
            return v!.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAllElementDoubles was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllElementDoubles is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllElementDoubles.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllElementDoubles.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllElementDoubles.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllElementDoubles completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllElementDoubles.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllElementDoubles could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllElementDoubles could not complete the requested XML operation.", exception);
        }
    }
}