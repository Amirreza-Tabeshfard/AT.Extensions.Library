using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualEmptyElementsExtensions
    {
    public static bool EqualEmptyElements(this XDocument left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this XElement left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this XNode left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this XContainer left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this XmlDocument left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this XmlElement left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this XmlNode left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this string left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this StringBuilder left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this char[] left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this byte[] left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this Stream left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this MemoryStream left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this TextReader left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this FileInfo left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this Uri left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this HttpResponseMessage left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this HttpContent left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this DirectoryInfo left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this JsonDocument left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    public static bool EqualEmptyElements(this object left, XNode right)
        {
        return EqualEmptyElementsPrivate(left, right);
    }

    private static bool EqualEmptyElementsPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for EqualEmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualEmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualEmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualEmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualEmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualEmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualEmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualEmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualEmptyElements could not complete the requested XML operation.", exception);
        }
    }
}