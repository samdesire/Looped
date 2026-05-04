import { ClubCard } from '../../components/ClubCard';
import CWIT from '../../assets/CWIT STUDENT COUNCIL PFP.png';
import './Clubs.css'
import { ClubsChatsHeader } from './ClubsChatsHeader';
export const Clubs = () => {
    return (
        <>
            <header>
                <ClubsChatsHeader />  
            </header>
            <main>
                <ClubCard clubName='CWIT Student Council' clubPfpSrc={CWIT} lastAnnouncement='PeerSIST Mentoring Program – Now Recruiting!' lastAnnouncementDataTime='7 hours ago' unread={true} undreadCount={3} />
            </main>

        </>
    );
}