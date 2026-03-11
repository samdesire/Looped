import './MessageCard.css'

type MessageType = {
    username: string;
    userPfpSrc: string;
    sent: boolean;
    sentTime?: string;
    messagesSentCount?: number;

    seen: boolean;
    seenTime?: string;

}

export const MessageCard = ({username, userPfpSrc, sent, messagesSentCount, seenTime} : MessageType) => {
    return (
        <div className="message_container">
            <div className="flex1">
                <img src={userPfpSrc} alt={`${username}'s profile photo`} className='message_user_pfp'/>
                <div className="message_info">
                    <h3>{username}</h3>
                    {sent ? <p className='message_info_text'>Sent you a message</p> : <p className='message_info_text'>Seen {seenTime}</p>}
                </div>
            </div>
            {messagesSentCount ? <span className='unread_message_count'>{messagesSentCount}</span> : <></>}
        </div>
    );
}