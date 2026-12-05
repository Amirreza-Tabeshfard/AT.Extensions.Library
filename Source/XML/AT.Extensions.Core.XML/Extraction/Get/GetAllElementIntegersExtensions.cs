using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAllElementIntegersExtensions
    {
    public static IEnumerable<int> GetAllElementIntegers(this XDocument source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this XElement source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this XNode source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this XContainer source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this XmlDocument source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this XmlElement source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this XmlNode source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this string source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this StringBuilder source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this char[] source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this byte[] source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this Stream source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this MemoryStream source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this TextReader source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this FileInfo source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this Uri source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this HttpResponseMessage source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this HttpContent source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this DirectoryInfo source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this JsonDocument source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    public static IEnumerable<int> GetAllElementIntegers(this object source)
        {
        return GetAllElementIntegersPrivate(source);
    }

    private static IEnumerable<int> GetAllElementIntegersPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2);

            Int32? __LocalFunction0(XElement e)
                {
            return int.TryParse(e.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;
            }
            Boolean __LocalFunction1(Int32? v)
                {
            return v.HasValue;
            }
            Int32 __LocalFunction2(Int32? v)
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
            throw new InvalidOperationException("A required argument for GetAllElementIntegers was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllElementIntegers is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllElementIntegers.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllElementIntegers.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllElementIntegers.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllElementIntegers completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllElementIntegers.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllElementIntegers could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllElementIntegers could not complete the requested XML operation.", exception);
        }
    }
}