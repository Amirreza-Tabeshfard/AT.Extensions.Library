using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByDateExtensions
    {
    public static XDocument RemoveElementsByDate(this XDocument source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this XElement source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this XNode source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this XContainer source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this XmlDocument source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this XmlElement source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this XmlNode source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this string source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this StringBuilder source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this char[] source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this byte[] source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this Stream source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this MemoryStream source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this TextReader source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this FileInfo source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this Uri source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this HttpResponseMessage source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this HttpContent source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this DirectoryInfo source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this JsonDocument source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    public static XDocument RemoveElementsByDate(this object source, string dateAttributeName, DateTime threshold)
        {
        return RemoveElementsByDatePrivate(source, dateAttributeName, threshold);
    }

    private static XDocument RemoveElementsByDatePrivate(object? __xmlSource, string dateAttributeName, DateTime threshold)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return DateTime.TryParse(e.Attribute(dateAttributeName)?.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date) && date < threshold;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByDate was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByDate is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByDate.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByDate.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByDate.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByDate completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByDate.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByDate could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByDate could not complete the requested XML operation.", exception);
        }
    }
}