# rndr-stub

Developing Resonite renderers is complex, not well documented, and does not have strong pass/fail criteria.

Renderstub is a utility for testing renderer implementations throughout the development process.

## Installing

[.net 10](https://dotnet.microsoft.com/en-us/download), SDK preferred.

```bash
dotnet tool install -g Rfmk.RenderStub
```

### Updating to a newer version

```bash
dotnet tool update -g Rfmk.RenderStub
```

## Usage

### IPC Protocol Testing

The [IPC protocol](https://github.com/Yellow-Dog-Man/interprocess/) involves cross-process memory buffers with lock-free
mutations and kernel-level mutexes. The `ipc` subcommand is a reference implementation to test against (as long
as [Renderite](https://github.com/Yellow-Dog-Man/Renderite) doesn't change).

For C# renderers, use the [Renderite](https://github.com/Yellow-Dog-Man/Renderite) project, building your own copy of
the IPC library is not recommended.

The IPC protocol sends data in one direction, the renderer protocol creates multiple connections to send data back and
forth. The `ipc` command tests a single connection, in a single direction.

The tool segments commands by newlines, empty lines are empty commands. The tool supports two format kinds (`-k`) `text`
and `base64`.

* base64 - Reads or writes lines where the input is encoded as base64. Each inbound line is decoded to binary, and sent
  as a binary command.
* text - Reads or writes lines as UTF8 bytes. - *This is mainly useful for testing, reading messages that contain
  newlines will look the same as multiple messages.*

Record messages with `ipc read` and reply them back with `ipc write`.

#### Write

```bash
# Starting up a write channel
$ rndr-stub ipc write <channel_name> < <file_to_send.txt>
# Command returns when each row of the file is sent as a seperate binary message. Each row in the file is assumed to be base64 encoded.
```

```bash
# To send text payloads, instead of base64.
$ rndr-stub ipc write <channel_name> -m text
# Each typed row is a text message, ctl-c to exit
``` 

#### Read

```bash
# Starting up a read channel, messages are base64 encoded, one message per line.
$ rndr-stub ipc read <channel_name> > <file_to_read_to.txt>
```

```bash
# To decode incoming text messages
$ rndr-stub ipc read <channel_name> -m text
# ctl-c to exit
```

#### Self-Test Hello World

The tool can connect to itself to make a message pipe. Type into the terminal on the writer, and the message should
appear on the reader.

```bash
# Consumes the terminal and echos whatever was written to the channel.
rndr-stub ipc read hello-world -m text
```

```bash
# Blocks the terminal, terminals flush a single message through the channel on return.
rndr-stub ipc write hello-world -m text
```

