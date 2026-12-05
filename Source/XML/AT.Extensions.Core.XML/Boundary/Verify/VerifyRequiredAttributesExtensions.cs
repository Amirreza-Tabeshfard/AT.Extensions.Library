using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyRequiredAttributesExtensions
    {
    public static bool VerifyRequiredAttributes(this XDocument source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this XElement source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this XNode source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this XContainer source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this XmlDocument source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this XmlElement source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this XmlNode source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this string source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this StringBuilder source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this char[] source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this byte[] source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this Stream source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this MemoryStream source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this TextReader source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this FileInfo source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this Uri source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this HttpResponseMessage source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this HttpContent source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this DirectoryInfo source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this JsonDocument source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    public static bool VerifyRequiredAttributes(this object source, params string[] attributeNames)
        {
        return VerifyRequiredAttributesPrivate(source, attributeNames);
    }

    private static bool VerifyRequiredAttributesPrivate(object? __xmlSource, params string[] attributeNames)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Value;
            return attributeNames.All(__LocalFunction0);

            Boolean __LocalFunction0(String name)
                {
            return source.Attribute(name) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyRequiredAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyRequiredAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyRequiredAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyRequiredAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyRequiredAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyRequiredAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyRequiredAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyRequiredAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyRequiredAttributes could not complete the requested XML operation.", exception);
        }
    }
}