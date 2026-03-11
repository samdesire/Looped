import './ClubCard.css'

type ClubCardType = {
    clubName: string;
    clubPfpSrc: string;
    lastAnnouncement: string;
    lastAnnouncementDataTime: string;
    unread?: boolean;
    undreadCount: number;
}

export const ClubCard = ({clubName, clubPfpSrc, lastAnnouncement, lastAnnouncementDataTime, unread, undreadCount}: ClubCardType) => {
    return (
        <div className="club_card_container">
            <img src={clubPfpSrc} alt={`${clubName}'s club profile photo`} className='pfp_cont'/>
            <div className='name_announcement'>
                <h3>{clubName}</h3>
                <p className='last_announce'>{lastAnnouncement}</p>
            </div>
            <div className='last_date_time_unread'>
                <p>{lastAnnouncementDataTime}</p>
                {unread ? <div className='unread_count'>{undreadCount}</div> : <></>}
            </div>
        </div>
    );
}