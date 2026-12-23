/*
 
  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.
 
  Copyright (C) 2009-2011 Michael Möller <mmoeller@openhardwaremonitor.org>
	
*/

namespace OpenHardwareMonitor.Hardware {

  public delegate void SensorEventHandler(ISensor sensor);
  
  public enum HardwareType {
    Mainboard,
    SuperIO,
    CPU,
    RAM,
    GpuNvidia,
    GpuAti,    
    TBalancer,
    Heatmaster,
    HDD,
    GpuIntel,
    Network,
    Battery,
    Psu,
    Cooler,
    EmbeddedController,
    PowerMonitor
  }

  public interface IHardware : IElement {

    string Name { get; set; }

    /// <summary>
    /// The name the device gives itself, before any rename by the user.
    /// Whatever is worked out from a name (its power figures, which stored
    /// history is its own) uses this one, and so does what is shared.
    /// </summary>
    string DefaultName { get { return Name; } }

    Identifier Identifier { get; }

    HardwareType HardwareType { get; }

    string GetReport();

    void Update();

    IHardware[] SubHardware { get; }

    IHardware Parent { get; }

    ISensor[] Sensors { get; }

    event SensorEventHandler SensorAdded;
    event SensorEventHandler SensorRemoved;
  }
}
