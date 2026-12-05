using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllProcessingInstructionsExtensions
    {
    public static bool HasAllProcessingInstructions(this XDocument source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this XElement source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this XNode source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this XContainer source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this XmlDocument source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this XmlElement source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this XmlNode source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this string source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this StringBuilder source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this char[] source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this byte[] source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this Stream source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this MemoryStream source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this TextReader source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this FileInfo source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this Uri source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this HttpResponseMessage source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this HttpContent source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this DirectoryInfo source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this JsonDocument source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    public static bool HasAllProcessingInstructions(this object source)
        {
        return HasAllProcessingInstructionsPrivate(source);
    }

    private static bool HasAllProcessingInstructionsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XProcessingInstruction>().ToList(); return nodes.Count > 0 && nodes.All(__LocalFunction0);

            Boolean __LocalFunction0(XProcessingInstruction n)
                {
            return !string.IsNullOrWhiteSpace(n.Target);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllProcessingInstructions was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllProcessingInstructions is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllProcessingInstructions.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllProcessingInstructions.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllProcessingInstructions.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllProcessingInstructions completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllProcessingInstructions.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllProcessingInstructions could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllProcessingInstructions could not complete the requested XML operation.", exception);
        }
    }
}