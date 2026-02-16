import './postcard.css'

import { MoreHoriz } from '../assets/IconLibrary';
import { Heart, ChatBubbleEmpty, Repeat, SendDiagonal} from '../assets/IconLibrary';

export const PostCard = (props: {username: string; tag: string; tagTaxa: string; postBody: string; likeCount: number; commentCount: number; repostCount: number; shareCount: number; postDate: string}) => {
    return (
        <div className="post_container">
            <div className="post_head">
                <div>
                    <div className='user_tag'>
                        <h2>{props.username}</h2>
                        <span style={{backgroundColor: props.tagTaxa}}>{props.tag}</span>
                    </div>
                    <p className='post_time'>{props.postDate}</p>
                </div>
                <MoreHoriz />
            </div>
            <div className="post_body">
                <p>{props.postBody}</p>
            </div>
            <div className="post_footer">
                <div className="like">
                    <Heart />
                    <span>{props.likeCount}</span>
                </div>
                <div className="comment">
                    <ChatBubbleEmpty />
                    <span>{props.commentCount}</span>
                </div>
                <div className="repost">
                    <Repeat />
                    <span>{props.repostCount}</span>
                </div>
                <div className="share">
                    <SendDiagonal />
                    <span>{props.shareCount}</span>
                </div>
            </div>
        </div>
    );
}