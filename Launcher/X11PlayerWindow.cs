using System.Runtime.InteropServices;

// EWMH properties on the player's own X11/XWayland client window. XCB keeps
// disappearing windows and an unavailable window manager local to this connection.
internal sealed class X11PlayerWindow : IDisposable
{
    const string Xcb = "libxcb.so.1";
    readonly nint connection;
    readonly uint root, clients, pid, opacity, active;
    public X11PlayerWindow()
    {
        connection = xcb_connect(0, out int screen);
        try
        {
            if (xcb_connection_has_error(connection) != 0) throw new IOException("X11 display unavailable.");
            var screens = xcb_setup_roots_iterator(xcb_get_setup(connection));
            for (int i = 0; i < screen; i++) xcb_screen_next(ref screens);
            root = (uint)Marshal.ReadInt32(screens.Data);
            clients = Atom("_NET_CLIENT_LIST"); pid = Atom("_NET_WM_PID");
            opacity = Atom("_NET_WM_WINDOW_OPACITY"); active = Atom("_NET_ACTIVE_WINDOW");
        }
        catch { Dispose(); throw; }
    }
    uint Atom(string name)
    {
        nint reply = xcb_intern_atom_reply(connection, xcb_intern_atom(connection, 0, (ushort)name.Length, name), 0);
        if (reply == 0) throw new IOException("Could not query X11 atom.");
        try { return (uint)Marshal.ReadInt32(reply, 8); } finally { free(reply); }
    }
    int[] Values(uint window, uint property, uint type, uint limit)
    {
        var cookie = xcb_get_property(connection, 0, window, property, type, 0, limit);
        nint reply = xcb_get_property_reply(connection, cookie, 0);
        if (reply == 0) return [];
        try
        {
            if (Marshal.ReadByte(reply, 1) != 32) return [];
            var result = new int[xcb_get_property_value_length(reply) / 4];
            Marshal.Copy(xcb_get_property_value(reply), result, 0, result.Length);
            return result;
        }
        finally { free(reply); }
    }
    public nint Cover(int processId)
    {
        var windows = Values(root, clients, 33 /* WINDOW */, 4096);
        if (windows.Length == 0)
        {
            var children = Children(root);
            windows = children.Concat(children.SelectMany(id => Children((uint)id))).ToArray();
        }
        foreach (int candidate in windows)
        {
            uint window = unchecked((uint)candidate);
            if (Values(window, pid, 6 /* CARDINAL */, 1) is not [var owner] || owner != processId) continue;
            uint transparent = 0;
            xcb_change_property(connection, 0, window, opacity, 6, 32, 1, ref transparent);
            xcb_flush(connection);
            return (nint)window;
        }
        return 0;
    }
    int[] Children(uint window)
    {
        var reply = xcb_query_tree_reply(connection, xcb_query_tree(connection, window), 0);
        if (reply == 0) return [];
        try
        {
            var windows = new int[xcb_query_tree_children_length(reply)];
            Marshal.Copy(xcb_query_tree_children(reply), windows, 0, windows.Length);
            return windows;
        }
        finally { free(reply); }
    }
    public nint Foreground()
    {
        if (Values(root, active, 33, 1) is [var current]) return (nint)(uint)current;
        var reply = xcb_get_input_focus_reply(connection, xcb_get_input_focus(connection), 0);
        if (reply == 0) return 0;
        try
        {
            uint id = (uint)Marshal.ReadInt32(reply, 8);
            return id <= 1 || id == root ? 0 : (nint)id;
        }
        finally { free(reply); }
    }
    public void Align(nint handle, SplashWindow splash)
    {
        uint window = (uint)handle;
        var geometry = xcb_get_geometry_reply(connection, xcb_get_geometry(connection, window), 0);
        var translation = xcb_translate_coordinates_reply(connection,
            xcb_translate_coordinates(connection, window, root, 0, 0), 0);
        try
        {
            if (geometry == 0 || translation == 0) return;
            int width = (ushort)Marshal.ReadInt16(geometry, 16);
            int height = (ushort)Marshal.ReadInt16(geometry, 18);
            int x = Marshal.ReadInt16(translation, 12), y = Marshal.ReadInt16(translation, 14);
            bool fullscreen = Values(window, Atom("_NET_WM_STATE"), 4, 32)
                .Contains(unchecked((int)Atom("_NET_WM_STATE_FULLSCREEN")));
            splash.Align(x, y, width, height, fullscreen);
        }
        finally
        {
            if (geometry != 0) free(geometry);
            if (translation != 0) free(translation);
        }
    }
    public void Reveal(nint handle)
    {
        uint window = (uint)handle;
        xcb_delete_property(connection, window, opacity);
        xcb_flush(connection);
    }
    public void Focus(nint handle)
    {
        uint window = (uint)handle;
        // EWMH ClientMessage, source = application, timestamp = CurrentTime.
        var message = new byte[32];
        message[0] = 33; message[1] = 32;
        BitConverter.TryWriteBytes(message.AsSpan(4), window);
        BitConverter.TryWriteBytes(message.AsSpan(8), active);
        BitConverter.TryWriteBytes(message.AsSpan(12), 1u);
        xcb_send_event(connection, 0, root, (1u << 20) | (1u << 19), message);
        xcb_flush(connection);
    }
    public void Dispose() => xcb_disconnect(connection);
    [StructLayout(LayoutKind.Sequential)] struct Iterator { public nint Data; public int Remaining, Index; }
    [DllImport(Xcb)] static extern nint xcb_connect(nint display, out int screen);
    [DllImport(Xcb)] static extern int xcb_connection_has_error(nint connection);
    [DllImport(Xcb)] static extern nint xcb_get_setup(nint connection);
    [DllImport(Xcb)] static extern Iterator xcb_setup_roots_iterator(nint setup);
    [DllImport(Xcb)] static extern void xcb_screen_next(ref Iterator iterator);
    [DllImport(Xcb)] static extern uint xcb_intern_atom(nint connection, byte existing, ushort length, string name);
    [DllImport(Xcb)] static extern nint xcb_intern_atom_reply(nint connection, uint cookie, nint error);
    [DllImport(Xcb)] static extern uint xcb_get_property(nint connection, byte delete, uint window, uint atom, uint type, uint offset, uint length);
    [DllImport(Xcb)] static extern nint xcb_get_property_reply(nint connection, uint cookie, nint error);
    [DllImport(Xcb)] static extern int xcb_get_property_value_length(nint reply);
    [DllImport(Xcb)] static extern nint xcb_get_property_value(nint reply);
    [DllImport(Xcb)] static extern uint xcb_change_property(nint connection, byte mode, uint window, uint property, uint type, byte format, uint length, ref uint data);
    [DllImport(Xcb)] static extern uint xcb_delete_property(nint connection, uint window, uint property);
    [DllImport(Xcb)] static extern uint xcb_send_event(nint connection, byte propagate, uint destination, uint mask, byte[] message);
    [DllImport(Xcb)] static extern int xcb_flush(nint connection);
    [DllImport(Xcb)] static extern uint xcb_get_input_focus(nint connection);
    [DllImport(Xcb)] static extern uint xcb_get_geometry(nint connection, uint window);
    [DllImport(Xcb)] static extern nint xcb_get_geometry_reply(nint connection, uint cookie, nint error);
    [DllImport(Xcb)] static extern uint xcb_translate_coordinates(nint connection, uint source, uint destination, short x, short y);
    [DllImport(Xcb)] static extern nint xcb_translate_coordinates_reply(nint connection, uint cookie, nint error);
    [DllImport(Xcb)] static extern nint xcb_get_input_focus_reply(nint connection, uint cookie, nint error);
    [DllImport(Xcb)] static extern uint xcb_query_tree(nint connection, uint window);
    [DllImport(Xcb)] static extern nint xcb_query_tree_reply(nint connection, uint cookie, nint error);
    [DllImport(Xcb)] static extern int xcb_query_tree_children_length(nint reply);
    [DllImport(Xcb)] static extern nint xcb_query_tree_children(nint reply);
    [DllImport(Xcb)] static extern void xcb_disconnect(nint connection);
    [DllImport("libc")] static extern void free(nint pointer);
}
