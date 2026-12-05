using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareProcessingInstructionCountExtensions
    {
    public static bool CompareProcessingInstructionCount(this XDocument left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this XElement left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this XNode left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this XContainer left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this XmlDocument left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this XmlElement left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this XmlNode left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this string left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this StringBuilder left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this char[] left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this byte[] left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this Stream left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this MemoryStream left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this TextReader left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this FileInfo left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this Uri left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this HttpResponseMessage left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this HttpContent left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this DirectoryInfo left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this JsonDocument left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    public static bool CompareProcessingInstructionCount(this object left, XNode right)
        {
        return CompareProcessingInstructionCountPrivate(left, right);
    }

    private static bool CompareProcessingInstructionCountPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.ProcessingInstructions(left).Count() == XmlComparisonRuntime.ProcessingInstructions(right).Count();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareProcessingInstructionCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareProcessingInstructionCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareProcessingInstructionCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareProcessingInstructionCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareProcessingInstructionCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareProcessingInstructionCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareProcessingInstructionCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareProcessingInstructionCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareProcessingInstructionCount could not complete the requested XML operation.", exception);
        }
    }
}