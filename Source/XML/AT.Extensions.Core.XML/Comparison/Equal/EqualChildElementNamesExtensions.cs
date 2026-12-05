using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualChildElementNamesExtensions
    {
    public static bool EqualChildElementNames(this XDocument left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this XElement left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this XNode left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this XContainer left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this XmlDocument left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this XmlElement left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this XmlNode left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this string left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this StringBuilder left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this char[] left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this byte[] left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this Stream left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this MemoryStream left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this TextReader left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this FileInfo left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this Uri left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this HttpResponseMessage left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this HttpContent left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this DirectoryInfo left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this JsonDocument left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    public static bool EqualChildElementNames(this object left, XNode right)
        {
        return EqualChildElementNamesPrivate(left, right);
    }

    private static bool EqualChildElementNamesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.ChildNames(left), XmlComparisonRuntime.ChildNames(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualChildElementNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualChildElementNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualChildElementNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualChildElementNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualChildElementNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualChildElementNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualChildElementNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualChildElementNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualChildElementNames could not complete the requested XML operation.", exception);
        }
    }
}