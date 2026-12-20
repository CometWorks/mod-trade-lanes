using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using ObjectBuilders.SafeZone;
using ParallelTasks;
using ProtoBuf;
using Sandbox.Common;
using Sandbox.Common.ObjectBuilders;
using Sandbox.Common.ObjectBuilders.Definitions;
using Sandbox.Definitions;
using Sandbox.Engine.Platform;
using Sandbox.Game;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Cube;
using Sandbox.Game.EntityComponents;
using Sandbox.Game.GameSystems;
using Sandbox.Game.Lights;
using Sandbox.Game.Localization;
using Sandbox.Game.World;
using Sandbox.Game.WorldEnvironment.ObjectBuilders;
using Sandbox.ModAPI;
using Sandbox.ModAPI.Interfaces.Terminal;
using SpaceEngineers.Game.Entities.Blocks.SafeZone;
using SpaceEngineers.Game.ModAPI;
using VRage;
//using static VRage.Audio.MyCueBank;
using VRage.Audio;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.Entities;
using VRage.Game.Entity;
using VRage.Game.Entity.UseObject;
using VRage.Game.ModAPI;
using VRage.Game.ObjectBuilders.Components;
using VRage.Library.Utils;
using VRage.ModAPI;
using VRage.Network;
using VRage.ObjectBuilders;
using VRage.ObjectBuilders.Voxels;
using VRage.Utils;
using VRage.Voxels;
using VRageMath;
using VRageRender.Lights;
using static VRage.Game.MyObjectBuilder_BehaviorTreeDecoratorNode;
using static VRage.Game.MyObjectBuilder_Checkpoint;
using static VRage.Game.MyObjectBuilder_CurveDefinition;
using static VRage.Game.MyObjectBuilder_SessionComponentMission;
using static VRageRender.MyBillboard;

//using Microsoft.Xml.Serialization.GeneratedAssembly;
//using static System.Collections.Specialized.BitVector32;

// FOR LOOKUP
/*
namespace Digi.AttachedLights
{
    public static class Utils
    {
        /// <summary>
        /// Gets the flare definition for getting SubGlares into lights.
        /// NOTE: The subglare type is prohibited so I can't return that directly, which is why I'm returning the definition.
        /// </summary>
        public static MyFlareDefinition GetFlareDefinition(string flareSubtypeId)
        {
            if (string.IsNullOrEmpty(flareSubtypeId))
                throw new ArgumentException("flareSubtypeId must not be null or empty!");

            var flareDefId = new MyDefinitionId(typeof(MyObjectBuilder_FlareDefinition), flareSubtypeId);
            var flareDef = MyDefinitionManager.Static.GetDefinition(flareDefId) as MyFlareDefinition;

            if (flareDef == null)
                throw new Exception($"Couldn't find flare subtype {flareSubtypeId}");

            return flareDef;
        }

        /// <summary>
        /// Converts a relative mod path into a full path for local machine.
        /// NOTE: Do not start <paramref name="relativeTexturePath"/> with a slash!
        /// </summary>
        public static string GetModTextureFullPath(string relativeTexturePath)
        {
            return Path.Combine(AttachedLightsSession.Instance.ModContext.ModPath, relativeTexturePath);
        }
    }
}
*/

namespace Psycho.Utils
{
    public class Utils
    {
        public IMyShipController GetController(IMyCubeGrid grid)
        {
            if (grid == null)
                return null;

            // Get all ship controllers on the grid
            var shipControllers = GetShipControllersFromGrid(grid);

            // Check for a controller currently being controlled by a player or autopilot
            foreach (var controller in shipControllers)
            {
                //if (controller.IsUnderControl || controller.IsAutopilotEnabled)
                if (controller.IsUnderControl)
                {
                    return controller; // Return the active controller
                }
            }

            // Check for the main cockpit
            foreach (var controller in shipControllers)
            {
                if (controller.IsMainCockpit)
                {
                    return controller; // Return the main cockpit if found
                }
            }

            // Check for occupied cockpit
            foreach (var controller in shipControllers)
            {
                if (controller.Pilot != null)
                {
                    return controller; // Return the first available cockpit if no main cockpit is found
                }
            }

            // Fallback: Return null if no active controller is found
            return null;
            // Fallback: Return the first available controller
            return shipControllers.FirstOrDefault();
        }

        public List<IMyShipController> GetShipControllersFromGrid(IMyCubeGrid grid)
        {
            var shipControllers = new List<IMyShipController>();

            // Ensure the grid is valid
            if (grid == null)
                return shipControllers;

            // Iterate through all blocks on the grid
            var fatBlocks = grid.GetFatBlocks<IMyCubeBlock>();
            foreach (var block in fatBlocks)
            {
                IMyShipController controller = block as IMyShipController;
                // Check if the block is a ship controller
                if (controller != null)
                {
                    shipControllers.Add(controller);
                }
            }

            return shipControllers;
        }
    }
}
