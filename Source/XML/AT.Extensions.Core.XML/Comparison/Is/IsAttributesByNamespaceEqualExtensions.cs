using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsAttributesByNamespaceEqualExtensions
    {
    public static bool IsAttributesByNamespaceEqual(this XDocument left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this XElement left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this XNode left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this XContainer left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this XmlDocument left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this XmlElement left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this XmlNode left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this string left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this StringBuilder left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this char[] left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this byte[] left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this Stream left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this MemoryStream left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this TextReader left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this FileInfo left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this Uri left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this HttpResponseMessage left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this HttpContent left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this DirectoryInfo left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this JsonDocument left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    public static bool IsAttributesByNamespaceEqual(this object left, XNode right)
        {
        return IsAttributesByNamespaceEqualPrivate(left, right);
    }

    private static bool IsAttributesByNamespaceEqualPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for IsAttributesByNamespaceEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsAttributesByNamespaceEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsAttributesByNamespaceEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsAttributesByNamespaceEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsAttributesByNamespaceEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsAttributesByNamespaceEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsAttributesByNamespaceEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsAttributesByNamespaceEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsAttributesByNamespaceEqual could not complete the requested XML operation.", exception);
        }
    }
}