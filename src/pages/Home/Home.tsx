
import './Home.css'
import { TopNav } from './TopNav';
import { UserCard } from '../../components/UserCard';
import { PostCard } from '../../components/PostCard';
import { BottomNav } from './BottomNav';
import defaultPfp from '../../assets/default_pfp.avif'

export const Home = () => {
    return (
        <>
            <div className="header">
                <TopNav uniName='University of Maryland, Baltimore County' />
            </div>
            <body className="body_sec">
                <section className="suggested">
                    <div className="suggested_top">
                        <h3>Suggested for you</h3>
                        <p>see all</p>
                    </div>
                    <div className="suggested_cards">
                        <UserCard userName='Tom' userMajor='Computer Science' userProfilePhoto={defaultPfp} />
                        <UserCard userName='Josh' userMajor='Marketing' userProfilePhoto={defaultPfp} />
                        <UserCard userName='Ally' userMajor='Finance' userProfilePhoto={defaultPfp}/>
                    </div>
                </section>
                <section className="posts">
                    <PostCard username='NSBE' tag='Club' tagTaxa='#ffd700' postBody='Hackathon this weekend! Sign up now for a chance to win $500 and network with tech companies.' likeCount={154} commentCount={18} repostCount={2} shareCount={10} postDateTime='2hr ago' />
                    <PostCard username='Sam A' tag='Student' tagTaxa='#66a6da' postBody='SPEED I NEED THIS A!!' likeCount={42} commentCount={3} repostCount={4} shareCount={2} postDateTime='30s ago' />
                </section>
            </body>
            <div className="btm_nav">
                <BottomNav />
            </div>
        </>
    );
}