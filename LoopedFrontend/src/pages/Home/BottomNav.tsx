import './BottomNav.css'

import { ChatBubbleEmpty, HomeSimpleDoor, PlusSquare, Group} from '../../assets/IconLibrary';
import { NavLink } from 'react-router-dom';

export const BottomNav = () => {
    return (
        <div className="btm_nav_cont">
            <NavLink to='/'>
                <HomeSimpleDoor className='icon' />
            </NavLink>
            <NavLink to='/chats'>
                <ChatBubbleEmpty className='icon' />
            </NavLink>
            {/* <NavLink to='/clubs'>
                <ChatBubbleEmpty className='icon'/>
            </NavLink> */}
            <NavLink to='/post'>
                <PlusSquare className='icon' />
            </NavLink>
            <NavLink to='/studygroups'>
                <Group className='icon'/>
            </NavLink>
            {/* <NavLink to='/user-profile'>
                <ProfileCircle  className='icon'/>
            </NavLink> */}
        </div>
    );
}