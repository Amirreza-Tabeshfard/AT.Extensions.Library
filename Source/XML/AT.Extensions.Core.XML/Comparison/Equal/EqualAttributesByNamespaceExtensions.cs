using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualAttributesByNamespaceExtensions
    {
    public static bool EqualAttributesByNamespace(this XDocument left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this XElement left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this XNode left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this XContainer left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this XmlDocument left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this XmlElement left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this XmlNode left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this string left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this StringBuilder left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this char[] left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this byte[] left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this Stream left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this MemoryStream left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this TextReader left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this FileInfo left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this Uri left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this HttpResponseMessage left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this HttpContent left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this DirectoryInfo left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this JsonDocument left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    public static bool EqualAttributesByNamespace(this object left, XNode right)
        {
        return EqualAttributesByNamespacePrivate(left, right);
    }

    private static bool EqualAttributesByNamespacePrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.Attributes(left).Where(__LocalFunction0).Select(__LocalFunction1), XmlComparisonRuntime.Attributes(right).Where(__LocalFunction2).Select(__LocalFunction3));

            Boolean __LocalFunction0(XAttribute a)
                {
            return !a.Name.NamespaceName.Equals(string.Empty, StringComparison.Ordinal);
            }
            String __LocalFunction1(XAttribute a)
                {
            return a.Name + "=" + a.Value;
            }
            Boolean __LocalFunction2(XAttribute a)
                {
            return !a.Name.NamespaceName.Equals(string.Empty, StringComparison.Ordinal);
            }
            String __LocalFunction3(XAttribute a)
                {
            return a.Name + "=" + a.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualAttributesByNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualAttributesByNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualAttributesByNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualAttributesByNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualAttributesByNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualAttributesByNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualAttributesByNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualAttributesByNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualAttributesByNamespace could not complete the requested XML operation.", exception);
        }
    }
}