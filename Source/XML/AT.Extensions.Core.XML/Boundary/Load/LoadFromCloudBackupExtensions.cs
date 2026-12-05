using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromCloudBackupExtensions
    {
    public static XDocument LoadFromCloudBackup(this object source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XDocument source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XElement source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XNode source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XContainer source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XmlDocument source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XmlElement source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this XmlNode source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this string source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this StringBuilder source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this char[] source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this byte[] source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this Stream source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this MemoryStream source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this TextReader source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this FileInfo source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this DirectoryInfo source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this Uri source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this HttpResponseMessage source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this HttpContent source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this JsonDocument source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    public static XDocument LoadFromCloudBackup(this IEnumerable<XElement> source)
        {
        return LoadFromCloudBackupPrivate(source);
    }

    private static XDocument LoadFromCloudBackupPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromCloudBackup was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromCloudBackup is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromCloudBackup.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromCloudBackup.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromCloudBackup.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromCloudBackup completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromCloudBackup.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromCloudBackup could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromCloudBackup could not complete the requested XML operation.", exception);
        }
    }
}