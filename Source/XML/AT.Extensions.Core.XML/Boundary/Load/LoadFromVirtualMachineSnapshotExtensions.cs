using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromVirtualMachineSnapshotExtensions
    {
    public static XDocument LoadFromVirtualMachineSnapshot(this object source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XDocument source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XElement source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XNode source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XContainer source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XmlDocument source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XmlElement source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this XmlNode source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this string source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this StringBuilder source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this char[] source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this byte[] source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this Stream source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this MemoryStream source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this TextReader source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this FileInfo source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this DirectoryInfo source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this Uri source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this HttpResponseMessage source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this HttpContent source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this JsonDocument source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    public static XDocument LoadFromVirtualMachineSnapshot(this IEnumerable<XElement> source)
        {
        return LoadFromVirtualMachineSnapshotPrivate(source);
    }

    private static XDocument LoadFromVirtualMachineSnapshotPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromVirtualMachineSnapshot was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromVirtualMachineSnapshot is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromVirtualMachineSnapshot.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromVirtualMachineSnapshot.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromVirtualMachineSnapshot.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromVirtualMachineSnapshot completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromVirtualMachineSnapshot.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromVirtualMachineSnapshot could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromVirtualMachineSnapshot could not complete the requested XML operation.", exception);
        }
    }
}