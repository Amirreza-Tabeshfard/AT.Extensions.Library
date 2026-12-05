using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareEmptyElementsExtensions
    {
    public static bool CompareEmptyElements(this XDocument left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this XElement left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this XNode left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this XContainer left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this XmlDocument left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this XmlElement left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this XmlNode left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this string left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this StringBuilder left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this char[] left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this byte[] left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this Stream left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this MemoryStream left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this TextReader left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this FileInfo left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this Uri left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this HttpResponseMessage left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this HttpContent left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this DirectoryInfo left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this JsonDocument left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    public static bool CompareEmptyElements(this object left, XNode right)
        {
        return CompareEmptyElementsPrivate(left, right);
    }

    private static bool CompareEmptyElementsPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for CompareEmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareEmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareEmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareEmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareEmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareEmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareEmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareEmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareEmptyElements could not complete the requested XML operation.", exception);
        }
    }
}