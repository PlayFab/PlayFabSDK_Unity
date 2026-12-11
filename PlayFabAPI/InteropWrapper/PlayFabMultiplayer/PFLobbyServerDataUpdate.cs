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

    public class PFLobbyServerDataUpdate
    {
        public PFLobbyServerDataUpdate()
        {
            this.ServerProperties = new Dictionary<string, string>();
        }

        internal unsafe PFLobbyServerDataUpdate(Interop.Multiplayer.PFLobbyServerDataUpdate interopStruct)
        {
            this.NewServer = interopStruct.newServer == null
                ? default
                : new PFEntityKey(*interopStruct.newServer);

            string[] serverPropertyKeys = InteropConverters.StringPtrToArray(interopStruct.serverPropertyKeys, interopStruct.serverPropertyCount);
            string[] serverPropertyValues = InteropConverters.StringPtrToArray(interopStruct.serverPropertyValues, interopStruct.serverPropertyCount);
            if (serverPropertyKeys.Length == serverPropertyValues.Length)
            {
                this.ServerProperties = Enumerable.Range(0, serverPropertyKeys.Length).ToDictionary(
                    i => serverPropertyKeys[i],
                    i => serverPropertyValues[i]);
            }
            else
            {
                throw new IndexOutOfRangeException("serverPropertyKeys and serverPropertyValues don't have same length");
            }
        }

        public PFEntityKey NewServer { get; set; }

        public IDictionary<string, string> ServerProperties { get; set; }

        internal unsafe Interop.Multiplayer.PFLobbyServerDataUpdate* ToPointer(InteropDisposableCollection disposableCollection)
        {
            Interop.Multiplayer.PFLobbyServerDataUpdate interopPtr = new Interop.Multiplayer.PFLobbyServerDataUpdate();

            interopPtr.newServer = null;
            if (!string.IsNullOrWhiteSpace(this.NewServer.Id))
            {
                InteropWrapper.DisposableBuffer disposableBuffer = disposableCollection.Add(new InteropWrapper.DisposableBuffer());
                interopPtr.newServer = (Interop.PFEntityKey*)disposableBuffer.AddBuffer(sizeof(Interop.PFEntityKey));
                PFEntityKey.ToInterop(this.NewServer, interopPtr.newServer, disposableBuffer);
            }

            InteropSizeT count;
            interopPtr.serverPropertyCount = this.ServerProperties != null ? Convert.ToUInt32(this.ServerProperties.Count) : 0;
            interopPtr.serverPropertyKeys = interopPtr.serverPropertyCount > 0 ? (sbyte**)InteropConverters.StringArrayToUTF8StringArray(this.ServerProperties.Keys.ToArray(), disposableCollection, out count) : null;
            interopPtr.serverPropertyValues = interopPtr.serverPropertyCount > 0 ? (sbyte**)InteropConverters.StringArrayToUTF8StringArray(this.ServerProperties.Values.ToArray(), disposableCollection, out count) : null;

            return (Interop.Multiplayer.PFLobbyServerDataUpdate*)InteropConverters.StructToPtr<Interop.Multiplayer.PFLobbyServerDataUpdate>(interopPtr, disposableCollection);
        }
    }
}
