import './ClubsChatsHeader.css'
import { Search } from '../../assets/IconLibrary';
import { GroupAdd } from '../../assets/IconLibrary';
import { NavLink } from 'react-router-dom';

export const ClubsChatsHeader = () => {
    return (
        <div className="clubschatheader_container">
            <NavLink to='/'>
                <GroupAdd />
            </NavLink>
            <NavLink to='/clubs' className='navlink clubs'>
                <h2>Clubs</h2>
            </NavLink>
            <NavLink to='/chats' className='navlink chats'>
                <h2>Inbox</h2>
            </NavLink>
            <Search />
        </div>
    );
}