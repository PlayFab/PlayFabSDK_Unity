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
    using PlayFab.InteropWrapper.Shared;

    public class PFMatchmakingTicketConfiguration
    {
        public PFMatchmakingTicketConfiguration()
        {
            this.MembersToMatchWith = new List<PFEntityKey>();
        }

        public PFMatchmakingTicketConfiguration(
            uint timeoutInSeconds,
            string queueName,
            List<PFEntityKey> membersToMatchWith)
        {
            this.TimeoutInSeconds = timeoutInSeconds;
            this.QueueName = queueName;
            this.MembersToMatchWith = membersToMatchWith;
        }

        public uint TimeoutInSeconds { get; set; }

        public string QueueName { get; set; }

        public List<PFEntityKey> MembersToMatchWith { get; set; }

        internal unsafe Interop.Multiplayer.PFMatchmakingTicketConfiguration* ToPointer(InteropDisposableCollection disposableCollection)
        {
            Interop.Multiplayer.PFMatchmakingTicketConfiguration interopPtr = new Interop.Multiplayer.PFMatchmakingTicketConfiguration();

            InteropUTF8StringPtr queueNamePtr = new InteropUTF8StringPtr(this.QueueName, disposableCollection);

            interopPtr.timeoutInSeconds = this.TimeoutInSeconds;
            interopPtr.queueName = queueNamePtr.Pointer;
            interopPtr.membersToMatchWithCount = (uint)this.MembersToMatchWith.Count;
            if (this.MembersToMatchWith.Count > 0)
            {
                Interop.PFEntityKey[] membersToMatchWith = new Interop.PFEntityKey[this.MembersToMatchWith.Count];
                for (int i = 0; i < this.MembersToMatchWith.Count; i++)
                {
                    InteropUTF8StringPtr idPtr = new InteropUTF8StringPtr(this.MembersToMatchWith[i].Id, disposableCollection);
                    InteropUTF8StringPtr typePtr = new InteropUTF8StringPtr(this.MembersToMatchWith[i].Type, disposableCollection);
                    membersToMatchWith[i].id = idPtr.Pointer;
                    membersToMatchWith[i].type = typePtr.Pointer;
                }

                fixed (Interop.PFEntityKey* membersToMatchWithArray = &membersToMatchWith[0])
                {
                    interopPtr.membersToMatchWith = membersToMatchWithArray;
                    return (Interop.Multiplayer.PFMatchmakingTicketConfiguration*)InteropConverters.StructToPtr<Interop.Multiplayer.PFMatchmakingTicketConfiguration>(interopPtr, disposableCollection);
                }
            }
            else
            {
                interopPtr.membersToMatchWith = null;
                return (Interop.Multiplayer.PFMatchmakingTicketConfiguration*)InteropConverters.StructToPtr<Interop.Multiplayer.PFMatchmakingTicketConfiguration>(interopPtr, disposableCollection);
            }
        }
    }
}
