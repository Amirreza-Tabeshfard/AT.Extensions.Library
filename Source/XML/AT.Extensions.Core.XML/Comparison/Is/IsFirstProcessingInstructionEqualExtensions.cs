using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsFirstProcessingInstructionEqualExtensions
    {
    public static bool IsFirstProcessingInstructionEqual(this XDocument left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this XElement left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this XNode left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this XContainer left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this XmlDocument left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this XmlElement left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this XmlNode left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this string left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this StringBuilder left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this char[] left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this byte[] left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this Stream left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this MemoryStream left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this TextReader left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this FileInfo left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this Uri left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this HttpResponseMessage left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this HttpContent left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this DirectoryInfo left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this JsonDocument left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsFirstProcessingInstructionEqual(this object left, XNode right)
        {
        return IsFirstProcessingInstructionEqualPrivate(left, right);
    }

    private static bool IsFirstProcessingInstructionEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.First(XmlComparisonRuntime.ProcessingInstructionEntries(left)), XmlComparisonRuntime.First(XmlComparisonRuntime.ProcessingInstructionEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsFirstProcessingInstructionEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsFirstProcessingInstructionEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsFirstProcessingInstructionEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsFirstProcessingInstructionEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsFirstProcessingInstructionEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsFirstProcessingInstructionEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsFirstProcessingInstructionEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsFirstProcessingInstructionEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsFirstProcessingInstructionEqual could not complete the requested XML operation.", exception);
        }
    }
}