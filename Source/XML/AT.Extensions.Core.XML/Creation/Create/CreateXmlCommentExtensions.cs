using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateXmlCommentExtensions
    {
    public static XComment CreateXmlComment(this string text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this StringBuilder text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this char[] text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this byte[] text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this XDocument text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this XElement text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this XmlDocument text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this XmlNode text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this Stream text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this MemoryStream text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this TextReader text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this FileInfo text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this Uri text)
        {
        return CreateXmlCommentPrivate(text);
    }

    public static XComment CreateXmlComment(this object text)
        {
        return CreateXmlCommentPrivate(text);
    }

    private static XComment CreateXmlCommentPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var text = __xmlSource as string;
            if (text is null) text = XmlExtensionRuntime.ToXmlString(__xmlSource);
            ArgumentNullException.ThrowIfNull(text); var safeText = text.Replace("--", "- -", StringComparison.Ordinal); if (safeText.EndsWith("-", StringComparison.Ordinal)) safeText += " "; return new XComment(safeText);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateXmlComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateXmlComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateXmlComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateXmlComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateXmlComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateXmlComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateXmlComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateXmlComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateXmlComment could not complete the requested XML operation.", exception);
        }
    }
}