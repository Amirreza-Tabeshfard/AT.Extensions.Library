using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualSiblingNamesExtensions
    {
    public static bool EqualSiblingNames(this XDocument left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this XElement left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this XNode left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this XContainer left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this XmlDocument left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this XmlElement left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this XmlNode left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this string left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this StringBuilder left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this char[] left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this byte[] left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this Stream left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this MemoryStream left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this TextReader left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this FileInfo left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this Uri left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this HttpResponseMessage left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this HttpContent left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this DirectoryInfo left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this JsonDocument left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    public static bool EqualSiblingNames(this object left, XNode right)
        {
        return EqualSiblingNamesPrivate(left, right);
    }

    private static bool EqualSiblingNamesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.SiblingNames(left), XmlComparisonRuntime.SiblingNames(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualSiblingNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualSiblingNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualSiblingNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualSiblingNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualSiblingNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualSiblingNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualSiblingNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualSiblingNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualSiblingNames could not complete the requested XML operation.", exception);
        }
    }
}