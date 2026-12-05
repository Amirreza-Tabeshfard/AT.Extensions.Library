using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualFirstProcessingInstructionExtensions
    {
    public static bool EqualFirstProcessingInstruction(this XDocument left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this XElement left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this XNode left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this XContainer left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this XmlDocument left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this XmlElement left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this XmlNode left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this string left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this StringBuilder left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this char[] left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this byte[] left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this Stream left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this MemoryStream left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this TextReader left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this FileInfo left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this Uri left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this HttpResponseMessage left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this HttpContent left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this DirectoryInfo left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this JsonDocument left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    public static bool EqualFirstProcessingInstruction(this object left, XNode right)
        {
        return EqualFirstProcessingInstructionPrivate(left, right);
    }

    private static bool EqualFirstProcessingInstructionPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for EqualFirstProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualFirstProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualFirstProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualFirstProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualFirstProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualFirstProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualFirstProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualFirstProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualFirstProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}