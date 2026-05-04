import { ClubsChatsHeader } from '../Clubs/ClubsChatsHeader';
import './Chats.css'
import { MessageCard } from '../../components/MessageCard';
import defaultPfp from '../../assets/default_pfp.avif'

export const Chats = () => {
    return (
        <>
            <header>
                <ClubsChatsHeader />  
            </header>
            <main>
                <MessageCard username='Patrick_Mahomes' userPfpSrc={defaultPfp} sent={true} messagesSentCount={2} seen={false} />
                <MessageCard username='n3xt_g3neration' userPfpSrc={defaultPfp} sent={true} messagesSentCount={1} seen={false} />
                <MessageCard username='joshall3n_' userPfpSrc={defaultPfp} sent={true} seen={false} />

            </main>
        </>
    );
}