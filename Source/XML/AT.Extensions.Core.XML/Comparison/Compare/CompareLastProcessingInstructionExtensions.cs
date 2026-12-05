using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareLastProcessingInstructionExtensions
    {
    public static bool CompareLastProcessingInstruction(this XDocument left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this XElement left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this XNode left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this XContainer left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this XmlDocument left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this XmlElement left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this XmlNode left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this string left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this StringBuilder left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this char[] left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this byte[] left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this Stream left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this MemoryStream left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this TextReader left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this FileInfo left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this Uri left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this HttpResponseMessage left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this HttpContent left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this DirectoryInfo left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this JsonDocument left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    public static bool CompareLastProcessingInstruction(this object left, XNode right)
        {
        return CompareLastProcessingInstructionPrivate(left, right);
    }

    private static bool CompareLastProcessingInstructionPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.ProcessingInstructionEntries(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.ProcessingInstructionEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareLastProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareLastProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareLastProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareLastProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareLastProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareLastProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareLastProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareLastProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareLastProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}