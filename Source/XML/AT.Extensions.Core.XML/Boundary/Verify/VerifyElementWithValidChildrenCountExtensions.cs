using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementWithValidChildrenCountExtensions
    {
    public static bool VerifyElementWithValidChildrenCount(this XDocument source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this XElement source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this XNode source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this XContainer source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this XmlDocument source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this XmlElement source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this XmlNode source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this string source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this StringBuilder source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this char[] source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this byte[] source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this Stream source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this MemoryStream source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this TextReader source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this FileInfo source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this Uri source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this HttpResponseMessage source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this HttpContent source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this DirectoryInfo source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this JsonDocument source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementWithValidChildrenCount(this object source, int expectedCount)
        {
        return VerifyElementWithValidChildrenCountPrivate(source, expectedCount);
    }

    private static bool VerifyElementWithValidChildrenCountPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return XmlExtensionRuntime.AllElements(source).All(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Elements().Count() == expectedCount;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementWithValidChildrenCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementWithValidChildrenCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementWithValidChildrenCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementWithValidChildrenCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementWithValidChildrenCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementWithValidChildrenCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementWithValidChildrenCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementWithValidChildrenCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementWithValidChildrenCount could not complete the requested XML operation.", exception);
        }
    }
}