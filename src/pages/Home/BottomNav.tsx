import './BottomNav.css'

import { ChatBubbleEmpty, HomeSimpleDoor, PlusSquare, Group, ProfileCircle} from '../../assets/IconLibrary';

export const BottomNav = () => {
    return (
        <div className="btm_nav_cont">
            <HomeSimpleDoor className='icon' />
            <ChatBubbleEmpty className='icon' />
            <PlusSquare className='icon' />
            <Group  className='icon' />
            <ProfileCircle  className='icon'/>
        </div>
    );
}