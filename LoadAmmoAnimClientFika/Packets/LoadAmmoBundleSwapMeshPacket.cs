using Fika.Core.Networking.LiteNetLib.Utils;

namespace Manimal.LoadAmmoAnim.Fika.Packets
{
    // sent during a chained mag swap (CLA path). observers change magazines
    // on the same controller. the next one can go the other way, out instead of in.
    public struct LoadAmmoBundleSwapMeshPacket : INetSerializable
    {
        public int NetId;
        public string NewMagTemplateId;
        public float LoadOneAmmoSpeed;
        public bool Unloading;

        public void Serialize(NetDataWriter writer)
        {
            writer.Put(NetId);
            writer.Put(NewMagTemplateId ?? string.Empty);
            writer.Put(LoadOneAmmoSpeed);
            writer.Put(Unloading);
        }

        public void Deserialize(NetDataReader reader)
        {
            NetId = reader.GetInt();
            NewMagTemplateId = reader.GetString();
            LoadOneAmmoSpeed = reader.GetFloat();
            Unloading = reader.GetBool();
        }
    }
}
