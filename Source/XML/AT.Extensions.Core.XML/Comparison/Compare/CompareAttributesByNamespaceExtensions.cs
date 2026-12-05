using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareAttributesByNamespaceExtensions
    {
    public static bool CompareAttributesByNamespace(this XDocument left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this XElement left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this XNode left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this XContainer left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this XmlDocument left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this XmlElement left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this XmlNode left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this string left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this StringBuilder left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this char[] left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this byte[] left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this Stream left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this MemoryStream left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this TextReader left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this FileInfo left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this Uri left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this HttpResponseMessage left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this HttpContent left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this DirectoryInfo left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this JsonDocument left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    public static bool CompareAttributesByNamespace(this object left, XNode right)
        {
        return CompareAttributesByNamespacePrivate(left, right);
    }

    private static bool CompareAttributesByNamespacePrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for CompareAttributesByNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareAttributesByNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareAttributesByNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareAttributesByNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareAttributesByNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareAttributesByNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareAttributesByNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareAttributesByNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareAttributesByNamespace could not complete the requested XML operation.", exception);
        }
    }
}