/*
 * PlayFab Unity SDK
 *
 * Copyright (c) Microsoft Corporation
 *
 * MIT License
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy of this
 * software and associated documentation files (the "Software"), to deal in the Software
 * without restriction, including without limitation the rights to use, copy, modify, merge,
 * publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
 * to whom the Software is furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in all copies or
 * substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED *AS IS*, WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
 * INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
 * PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
 * FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
 * OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
 * DEALINGS IN THE SOFTWARE.
 */

namespace PlayFab.InteropWrapper.Multiplayer
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.InteropServices;
    using PlayFab.Interop.Multiplayer;
    using PlayFab.InteropWrapper.Shared;

    public class PFLobbyDataUpdate
    {
        public PFLobbyDataUpdate()
        {
            this.LobbyProperties = new Dictionary<string, string>();
        }

        internal unsafe PFLobbyDataUpdate(Interop.Multiplayer.PFLobbyDataUpdate interopStruct)
        {
            this.NewOwner = interopStruct.newOwner == null
                ? default
                : new PFEntityKey(*interopStruct.newOwner);
            this.MaxMemberCount = InteropConverters.PtrToStruct<uint>((IntPtr)interopStruct.maxMemberCount);
            this.AccessPolicy = InteropConverters.PtrToStruct<PlayFab.Multiplayer.LobbyAccessPolicy>((IntPtr)interopStruct.accessPolicy);
            this.MembershipLock = InteropConverters.PtrToStruct<PlayFab.Multiplayer.LobbyMembershipLock>((IntPtr)interopStruct.membershipLock);

            string[] lobbyPropertyKeys = InteropConverters.StringPtrToArray(interopStruct.lobbyPropertyKeys, interopStruct.lobbyPropertyCount);
            string[] lobbyPropertyValues = InteropConverters.StringPtrToArray(interopStruct.lobbyPropertyValues, interopStruct.lobbyPropertyCount);
            if (lobbyPropertyKeys.Length == lobbyPropertyValues.Length)
            {
                this.LobbyProperties = Enumerable.Range(0, lobbyPropertyKeys.Length).ToDictionary(
                    i => lobbyPropertyKeys[i],
                    i => lobbyPropertyValues[i]);
            }
            else
            {
                throw new IndexOutOfRangeException("lobbyPropertyKeys and lobbyPropertyValues don't have same length");
            }
        }

        public PFEntityKey NewOwner { get; set; }

        public uint? MaxMemberCount { get; set; }

        public PlayFab.Multiplayer.LobbyAccessPolicy? AccessPolicy { get; set; }

        public PlayFab.Multiplayer.LobbyMembershipLock? MembershipLock { get; set; }

        public IDictionary<string, string> SearchProperties { get; set; }

        public IDictionary<string, string> LobbyProperties { get; set; }

        internal unsafe Interop.Multiplayer.PFLobbyDataUpdate* ToPointer(InteropDisposableCollection disposableCollection)
        {
            Interop.Multiplayer.PFLobbyDataUpdate interopPtr = new Interop.Multiplayer.PFLobbyDataUpdate();

            interopPtr.newOwner = null;
            if (!string.IsNullOrWhiteSpace(this.NewOwner.Id))
            {
                InteropWrapper.DisposableBuffer disposableBuffer = disposableCollection.Add(new InteropWrapper.DisposableBuffer());
                interopPtr.newOwner = (Interop.PFEntityKey*)disposableBuffer.AddBuffer(sizeof(Interop.PFEntityKey));
                PFEntityKey.ToInterop(this.NewOwner, interopPtr.newOwner, disposableBuffer);
            }
            interopPtr.maxMemberCount = this.MaxMemberCount.HasValue ? (uint*)InteropConverters.StructToPtr<uint>(this.MaxMemberCount.Value, disposableCollection) : null;
            interopPtr.accessPolicy = this.AccessPolicy.HasValue ? (Interop.Multiplayer.PFLobbyAccessPolicy*)InteropConverters.StructToPtr<Interop.Multiplayer.PFLobbyAccessPolicy>((Interop.Multiplayer.PFLobbyAccessPolicy)this.AccessPolicy.Value, disposableCollection) : null;
            interopPtr.membershipLock = this.MembershipLock.HasValue ? (Interop.Multiplayer.PFLobbyMembershipLock*)InteropConverters.StructToPtr<Interop.Multiplayer.PFLobbyMembershipLock>((Interop.Multiplayer.PFLobbyMembershipLock)this.MembershipLock.Value, disposableCollection) : null;

            InteropSizeT count;
            interopPtr.searchPropertyCount = this.SearchProperties != null ? Convert.ToUInt32(this.SearchProperties.Count) : 0;
            interopPtr.searchPropertyKeys = interopPtr.searchPropertyCount > 0 ? (sbyte**)InteropConverters.StringArrayToUTF8StringArray(this.SearchProperties.Keys.ToArray(), disposableCollection, out count) : null;
            interopPtr.searchPropertyValues = interopPtr.searchPropertyCount > 0 ? (sbyte**)InteropConverters.StringArrayToUTF8StringArray(this.SearchProperties.Values.ToArray(), disposableCollection, out count) : null;

            interopPtr.lobbyPropertyCount = this.LobbyProperties != null ? Convert.ToUInt32(this.LobbyProperties.Count) : 0;
            interopPtr.lobbyPropertyKeys = interopPtr.lobbyPropertyCount > 0 ? (sbyte**)InteropConverters.StringArrayToUTF8StringArray(this.LobbyProperties.Keys.ToArray(), disposableCollection, out count) : null;
            interopPtr.lobbyPropertyValues = interopPtr.lobbyPropertyCount > 0 ? (sbyte**)InteropConverters.StringArrayToUTF8StringArray(this.LobbyProperties.Values.ToArray(), disposableCollection, out count) : null;

            return (Interop.Multiplayer.PFLobbyDataUpdate*)InteropConverters.StructToPtr<Interop.Multiplayer.PFLobbyDataUpdate>(interopPtr, disposableCollection);
        }
    }
}
