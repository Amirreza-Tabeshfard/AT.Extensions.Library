using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsEmptyElementsEqualExtensions
    {
    public static bool IsEmptyElementsEqual(this XDocument left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this XElement left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this XNode left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this XContainer left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this XmlDocument left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this XmlElement left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this XmlNode left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this string left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this StringBuilder left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this char[] left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this byte[] left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this Stream left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this MemoryStream left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this TextReader left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this FileInfo left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this Uri left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this HttpResponseMessage left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this HttpContent left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this DirectoryInfo left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this JsonDocument left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    public static bool IsEmptyElementsEqual(this object left, XNode right)
        {
        return IsEmptyElementsEqualPrivate(left, right);
    }

    private static bool IsEmptyElementsEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.Elements(left).Where(__LocalFunction0).Select(__LocalFunction1), XmlComparisonRuntime.Elements(right).Where(__LocalFunction2).Select(__LocalFunction3));

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
            }
            String __LocalFunction1(XElement e)
                {
            return e.Name + "=" + e.Value;
            }
            Boolean __LocalFunction2(XElement e)
                {
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
            }
            String __LocalFunction3(XElement e)
                {
            return e.Name + "=" + e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsEmptyElementsEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsEmptyElementsEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsEmptyElementsEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsEmptyElementsEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsEmptyElementsEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsEmptyElementsEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsEmptyElementsEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsEmptyElementsEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsEmptyElementsEqual could not complete the requested XML operation.", exception);
        }
    }
}