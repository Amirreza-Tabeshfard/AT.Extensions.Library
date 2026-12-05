using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualChildElementExistenceExtensions
    {
    public static bool EqualChildElementExistence(this XDocument left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this XElement left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this XNode left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this XContainer left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this XmlDocument left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this XmlElement left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this XmlNode left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this string left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this StringBuilder left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this char[] left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this byte[] left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this Stream left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this MemoryStream left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this TextReader left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this FileInfo left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this Uri left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this HttpResponseMessage left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this HttpContent left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this DirectoryInfo left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this JsonDocument left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    public static bool EqualChildElementExistence(this object left, XNode right)
        {
        return EqualChildElementExistencePrivate(left, right);
    }

    private static bool EqualChildElementExistencePrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Children(left).Any() == XmlComparisonRuntime.Children(right).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualChildElementExistence was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualChildElementExistence is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualChildElementExistence.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualChildElementExistence.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualChildElementExistence.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualChildElementExistence completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualChildElementExistence.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualChildElementExistence could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualChildElementExistence could not complete the requested XML operation.", exception);
        }
    }
}