using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromVoiceRecognitionExtensions
    {
    public static XDocument LoadFromVoiceRecognition(this object source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XDocument source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XElement source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XNode source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XContainer source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XmlDocument source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XmlElement source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this XmlNode source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this string source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this StringBuilder source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this char[] source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this byte[] source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this Stream source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this MemoryStream source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this TextReader source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this FileInfo source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this DirectoryInfo source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this Uri source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this HttpResponseMessage source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this HttpContent source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this JsonDocument source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    public static XDocument LoadFromVoiceRecognition(this IEnumerable<XElement> source)
        {
        return LoadFromVoiceRecognitionPrivate(source);
    }

    private static XDocument LoadFromVoiceRecognitionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for LoadFromVoiceRecognition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromVoiceRecognition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromVoiceRecognition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromVoiceRecognition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromVoiceRecognition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromVoiceRecognition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromVoiceRecognition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromVoiceRecognition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromVoiceRecognition could not complete the requested XML operation.", exception);
        }
    }
}