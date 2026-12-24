namespace lhwm_bridge;

using System;
using System.Runtime.InteropServices;
using LibreHardwareMonitor.Hardware;

[StructLayout(LayoutKind.Sequential)]
public readonly struct ControlPtr : IDisposable
{
    /// <summary>
    /// Pointer to the GCHandle for the hardware instance
    /// </summary>
    private readonly IntPtr data;

    public static ControlPtr Null = new ControlPtr(IntPtr.Zero);

    ControlPtr(IntPtr ptr)
    {
        data = ptr;
    }

    /// <summary>
    /// Create a new control pointer from a control item
    /// </summary>
    /// <param name="control">The control item</param>
    public ControlPtr(IControl control)
    {
        data = GCHandle.ToIntPtr(GCHandle.Alloc(control));
    }

    /// <summary>
    /// Get the references control item
    /// </summary>
    IControl control
    {
        get
        {
            if (data == IntPtr.Zero)
            {
                throw new InvalidOperationException("control is null");
            }

            var handle = GCHandle.FromIntPtr(data);

            if (handle.Target is IControl control)
            {
                return control;
            }

            throw new InvalidCastException("GCHandle target is not of type IControl.");
        }
    }

    /// <summary>
    /// Get the identifier of a hardware item
    /// </summary>
    /// <returns>The identifier</returns>
    public Utf8Ptr getIdentifier()
    {
        return new Utf8Ptr(control.Identifier.ToString());
    }

    /// <summary>
    /// Get the max software value of a control item
    /// </summary>
    /// <returns>The current max sofwtare value</returns>
    public float? MaxSoftwareValue()
    {
        return control.MaxSoftwareValue;
    }

    /// <summary>
    /// Get the min software value of a control item
    /// </summary>
    /// <returns>The current min sofwtare value</returns>
    public float? MinSoftwareValue()
    {
        return control.MinSoftwareValue;
    }

    public SensorPtr Sensor() {
        return new SensorPtr(control.Sensor);
    }

    public float? SoftwareValue
    {
        get {
            return control.SoftwareValue;
        }
    }

    public void SetDefault()
    {
        control.SetDefault();
    }

    public void SetSoftware(float value)
    {
        control.SetSoftware(value);
    }

    /// <summary>
    /// Update the parent hardware to refresh the 
    /// control value
    /// </summary>
    public void Update()
    {
        control.Sensor.Hardware.Update();
    }

    /// <summary>
    /// Dispose of the pointer for this hardware item
    /// </summary>
    public void Dispose()
    {
        var handle = GCHandle.FromIntPtr(data);
        handle.Free();
    }
}
