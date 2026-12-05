using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveEmptyAttributesExtensions
    {
    public static XDocument RemoveEmptyAttributes(this XDocument source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this XElement source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this XNode source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this XContainer source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this XmlDocument source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this XmlElement source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this XmlNode source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this string source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this StringBuilder source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this char[] source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this byte[] source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this Stream source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this MemoryStream source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this TextReader source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this FileInfo source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this Uri source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this HttpResponseMessage source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this HttpContent source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this DirectoryInfo source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this JsonDocument source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    public static XDocument RemoveEmptyAttributes(this object source)
        {
        return RemoveEmptyAttributesPrivate(source);
    }

    private static XDocument RemoveEmptyAttributesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var attribute in source.Descendants().Attributes().Where(__LocalFunction0).ToList()) attribute.Remove();
            return source;

            Boolean __LocalFunction0(XAttribute a)
                {
            return string.IsNullOrWhiteSpace(a.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveEmptyAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveEmptyAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveEmptyAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveEmptyAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveEmptyAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveEmptyAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveEmptyAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveEmptyAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveEmptyAttributes could not complete the requested XML operation.", exception);
        }
    }
}